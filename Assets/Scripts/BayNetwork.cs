using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using Unity.Collections;
using Unity.Netcode;
using Unity.Netcode.Transports.UTP;
using UnityEngine;

/// <summary>Direct IPv4 sessions for trusted LANs. Each host owns its saved world.</summary>
public sealed class BayNetwork : MonoBehaviour
{
    [Serializable]
    public struct Piece : INetworkSerializeByMemcpy
    {
        public int id, kind;
        public Vector3 position;
        public int quarterTurns;
    }

    public struct Pose
    {
        public Vector3 position;
        public float yaw, speed, receivedAt;
        public bool grounded;

        public bool Valid => InBounds(position) && Mathf.Abs(yaw) <= 36000 && speed >= 0 && speed <= 100;
    }

    public Func<IReadOnlyList<Piece>> GetPieces;
    public Func<ulong, int, Vector3, int, bool> TryBuild;
    public Func<ulong, int, bool> TryRemove;
    public Action<List<Piece>> ApplySnapshot;
    public Action LeftSession;

    public string Status { get; private set; } = "Offline";
    public bool Online { get; private set; }
    public bool IsHost { get; private set; }
    public bool Connecting { get; private set; }
    public IReadOnlyDictionary<ulong, Pose> Remotes => remotes;

    const int MaxPlayers = 8, MaxPieces = 128, DefaultPort = 7777;
    const int PoseBytes = 5 * sizeof(float) + sizeof(byte);
    const string Movement = "bay.pose", Edit = "bay.edit", World = "bay.world";
    const string Full = "Session full";
    static readonly int PieceBytes = FastBufferWriter.GetWriteSize<Piece>();

    readonly Dictionary<ulong, Pose> remotes = new();
    readonly Dictionary<ulong, Pose> roster = new();
    readonly HashSet<ulong> seats = new();
    NetworkManager manager;
    UnityTransport transport;
    Pose local;
    bool dirty;
    float nextSend, deadline;

    static bool InBounds(Vector3 p) =>
        Mathf.Abs(p.x) <= 10000 && Mathf.Abs(p.y) <= 10000 && Mathf.Abs(p.z) <= 10000;

    static bool ValidPiece(Piece p) => p.kind >= 0 && p.kind <= 255 &&
        p.quarterTurns >= 0 && p.quarterTurns <= 3 && InBounds(p.position);

    public void Host(int port = DefaultPort, bool localOnly = false) => StartSession(true, "127.0.0.1", port, localOnly);

    public void Join(string address)
    {
        if (Online || Connecting) return;
        var parts = (address ?? "").Trim().Split(':');
        var host = parts[0].Equals("localhost", StringComparison.OrdinalIgnoreCase) ? "127.0.0.1" : parts[0];
        int port = DefaultPort;
        if (parts.Length > 2 || (parts.Length == 2 && !int.TryParse(parts[1], out port)) ||
            !IPAddress.TryParse(host, out var ip) || ip.AddressFamily != AddressFamily.InterNetwork ||
            ip.ToString() != host || ip.Equals(IPAddress.Any) || ip.GetAddressBytes()[0] >= 224)
        {
            Status = "Enter IPv4 or localhost, optionally :port";
            return;
        }
        StartSession(false, host, port);
    }

    void Setup()
    {
        // NGO expects its own root that survives scene loads. Configure before Awake.
        var root = new GameObject("Kiteport Network");
        root.SetActive(false);
        transport = root.AddComponent<UnityTransport>();
        transport.MaxConnectAttempts = 6;
        manager = root.AddComponent<NetworkManager>();
        manager.NetworkConfig = new NetworkConfig
        {
            NetworkTransport = transport, EnableSceneManagement = false,
            ConnectionApproval = true, ProtocolVersion = 1
        };
        manager.ConnectionApprovalCallback = (request, response) =>
        {
            // Reserve immediately, since several approvals can precede a connected event.
            response.Approved = seats.Count < MaxPlayers && seats.Add(request.ClientNetworkId);
            response.CreatePlayerObject = false;
            if (!response.Approved) response.Reason = Full;
        };
        manager.OnClientConnectedCallback += id =>
        {
            if (IsHost && id != 0) SendWorld(id);
        };
        manager.OnClientDisconnectCallback += id =>
        {
            seats.Remove(id);
            remotes.Remove(id);
            if (!IsHost && manager.DisconnectReason == Full) Status = Full;
        };
        manager.OnClientStopped += _ =>
        {
            if (Online || Connecting)
                ResetSession(Status == Full ? Full : Connecting ? "Could not join" : "Disconnected");
        };
        root.SetActive(true);
    }

    void StartSession(bool hosting, string host, int port, bool localOnly = false)
    {
        if (Online || Connecting) return;
        if (port < 1 || port > ushort.MaxValue) { Status = "Invalid port"; return; }
        if (!manager) Setup();
        if (manager.ShutdownInProgress || manager.IsListening) { Status = "Closing session"; return; }

        transport.SetConnectionData(true, host, (ushort)port, hosting && !localOnly ? "0.0.0.0" : host);
        if (!(hosting ? manager.StartHost() : manager.StartClient()))
        {
            ResetSession(hosting ? "Could not host on " + port : "Could not join");
            return;
        }
        IsHost = Online = hosting;
        Connecting = !hosting; // A guest can edit only after receiving the first world.
        Status = hosting ? "Hosting on port " + port : "Joining " + host + ":" + port;
        deadline = Time.unscaledTime + 12;
        nextSend = 0;
        var messages = manager.CustomMessagingManager;
        messages.RegisterNamedMessageHandler(Movement, ReceiveMovement);
        if (hosting) messages.RegisterNamedMessageHandler(Edit, ReceiveEdit);
        else messages.RegisterNamedMessageHandler(World, ReceiveWorld);
    }

    public void Leave()
    {
        if (manager && manager.IsListening && !manager.ShutdownInProgress) manager.Shutdown();
        ResetSession("Offline");
    }

    void ResetSession(string status)
    {
        bool restore = Online && !IsHost;
        Online = IsHost = Connecting = dirty = false;
        seats.Clear();
        remotes.Clear();
        Status = status;
        if (restore) LeftSession?.Invoke();
    }

    void OnDestroy()
    {
        if (!manager) return;
        Leave();
        Destroy(manager.gameObject);
    }

    public void SubmitPose(Vector3 position, float yaw, float speed, bool grounded)
    {
        var pose = new Pose { position = position, yaw = yaw, speed = speed, grounded = grounded };
        if (pose.Valid) local = pose;
    }

    void LateUpdate()
    {
        if (Connecting && Time.unscaledTime > deadline)
        {
            Leave();
            Status = "Join timed out";
        }
        if (!Online || manager.ShutdownInProgress || Time.unscaledTime < nextSend) return;
        nextSend = Time.unscaledTime + 0.05f;
        if (IsHost && manager.ConnectedClientsIds.Count <= 1) return;
        if (IsHost && dirty)
        {
            SendWorld(null);
            dirty = false;
        }

        // A complete, sequenced roster fits in one datagram and heals lost updates.
        using var writer = new FastBufferWriter(MaxPlayers * (PoseBytes + sizeof(ulong)), Allocator.Temp);
        if (IsHost) writer.WriteValueSafe(0UL);
        WritePose(writer, local);
        if (IsHost)
        {
            foreach (var pair in remotes)
            {
                writer.WriteValueSafe(pair.Key);
                WritePose(writer, pair.Value);
            }
            Broadcast(Movement, writer, NetworkDelivery.UnreliableSequenced);
        }
        else manager.CustomMessagingManager.SendNamedMessage(Movement, 0UL, writer, NetworkDelivery.UnreliableSequenced);
    }

    void Broadcast(string name, FastBufferWriter writer, NetworkDelivery delivery)
    {
        var ids = manager.ConnectedClientsIds;
        for (int i = 0; i < ids.Count; i++)
            if (ids[i] != 0) manager.CustomMessagingManager.SendNamedMessage(name, ids[i], writer, delivery);
    }

    static void WritePose(FastBufferWriter writer, Pose pose)
    {
        writer.WriteValueSafe(pose.position);
        writer.WriteValueSafe(pose.yaw);
        writer.WriteValueSafe(pose.speed);
        writer.WriteByteSafe((byte)(pose.grounded ? 1 : 0));
    }

    static bool ReadPose(FastBufferReader reader, out Pose pose)
    {
        reader.ReadValueSafe(out pose.position);
        reader.ReadValueSafe(out pose.yaw);
        reader.ReadValueSafe(out pose.speed);
        reader.ReadByteSafe(out byte grounded);
        pose.grounded = grounded == 1;
        pose.receivedAt = Time.unscaledTime;
        return grounded <= 1 && pose.Valid;
    }

    void ReceiveMovement(ulong sender, FastBufferReader reader)
    {
        if (!Online) return;
        int bytes = reader.Length - reader.Position;
        if (IsHost)
        {
            if (sender != 0 && manager.ConnectedClients.ContainsKey(sender) &&
                bytes == PoseBytes && ReadPose(reader, out var pose)) remotes[sender] = pose;
            return;
        }
        const int entry = sizeof(ulong) + PoseBytes;
        if (sender != 0 || bytes < entry || bytes > MaxPlayers * entry || bytes % entry != 0) return;
        roster.Clear();
        while (reader.Position < reader.Length)
        {
            reader.ReadValueSafe(out ulong id);
            if (!ReadPose(reader, out var pose) || !roster.TryAdd(id, pose)) return;
        }
        if (!roster.ContainsKey(0)) return;
        remotes.Clear();
        foreach (var pair in roster)
            if (pair.Key != manager.LocalClientId) remotes.Add(pair.Key, pair.Value);
    }

    // Zero requests a new host-assigned id. Positive ids request removal.
    public void RequestBuild(int kind, Vector3 position, int quarterTurns) =>
        Request(new Piece { kind = kind, position = position, quarterTurns = quarterTurns });

    public void RequestRemove(int id)
    {
        if (id > 0) Request(new Piece { id = id });
    }

    void Request(Piece edit)
    {
        if (Connecting || !ValidPiece(edit)) return;
        if (!Online || IsHost) { ApplyEdit(0, edit); return; }
        using var writer = new FastBufferWriter(PieceBytes, Allocator.Temp);
        writer.WriteValueSafe(edit);
        manager.CustomMessagingManager.SendNamedMessage(Edit, 0UL, writer);
    }

    void ReceiveEdit(ulong sender, FastBufferReader reader)
    {
        if (!IsHost || sender == 0 || !manager.ConnectedClients.ContainsKey(sender) ||
            reader.Length - reader.Position != PieceBytes) return;
        reader.ReadValueSafe(out Piece edit);
        if (edit.id >= 0 && ValidPiece(edit)) ApplyEdit(sender, edit);
    }

    void ApplyEdit(ulong sender, Piece edit)
    {
        bool changed = edit.id == 0
            ? GetPieces().Count < MaxPieces && TryBuild(sender, edit.kind, edit.position, edit.quarterTurns)
            : TryRemove(sender, edit.id);
        if (changed && IsHost) dirty = true;
    }

    void SendWorld(ulong? recipient)
    {
        var pieces = GetPieces();
        if (pieces.Count > MaxPieces) { Status = "World exceeds 128 pieces"; return; }
        using var writer = new FastBufferWriter(sizeof(int) + PieceBytes * pieces.Count, Allocator.Temp);
        writer.WriteValueSafe(pieces.Count);
        for (int i = 0; i < pieces.Count; i++) writer.WriteValueSafe(pieces[i]);
        const NetworkDelivery reliable = NetworkDelivery.ReliableFragmentedSequenced;
        if (recipient.HasValue) manager.CustomMessagingManager.SendNamedMessage(World, recipient.Value, writer, reliable);
        else Broadcast(World, writer, reliable);
    }

    void ReceiveWorld(ulong sender, FastBufferReader reader)
    {
        if (sender != 0 || IsHost || (!Connecting && !Online) || !reader.TryBeginRead(sizeof(int))) return;
        reader.ReadValueSafe(out int count);
        if (count < 0 || count > MaxPieces || reader.Length - reader.Position != count * PieceBytes) return;
        var pieces = new List<Piece>(count);
        var ids = new HashSet<int>();
        for (int i = 0; i < count; i++)
        {
            reader.ReadValueSafe(out Piece p);
            if (p.id <= 0 || !ids.Add(p.id) || !ValidPiece(p)) return;
            pieces.Add(p);
        }
        Connecting = false;
        Online = true;
        Status = "Connected";
        ApplySnapshot(pieces);
    }
}
