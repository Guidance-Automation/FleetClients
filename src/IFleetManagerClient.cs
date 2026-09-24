using GAAPICommon.Constructors;
using GAAPICommon.Enums;
using GAAPICommon.Messages;
using GAAPICommon.Services.FleetManager;
using System.Net;

namespace Guidance.FleetClients;

/// <summary>
/// Client for interacting with the FleetManager service.
/// </summary>
public interface IFleetManagerClient : IDisposable
{
    /// <summary>
    /// Event that is triggered when the fleet state is updated.
    /// </summary>
    public event Action<FleetState>? FleetStateUpdated;

    /// <summary>
    /// Creates a virtual vehicle.
    /// </summary>
    /// <param name="pose">The initial pose of the vehicle.</param>
    /// <returns>True if the vehicle was created successfully, otherwise false.</returns>
    public IPAddress? CreateVirtualVehicle(PoseDto pose);

    /// <summary>
    /// Creates a virtual vehicle asynchronously.
    /// </summary>
    /// <param name="pose">The initial pose of the vehicle.</param>
    /// <returns>True if the vehicle was created successfully, otherwise false.</returns>
    public Task<IPAddress?> CreateVirtualVehicleAsync(PoseDto pose);

    /// <summary>
    /// Get the latest fleet state.
    /// </summary>
    /// <returns>The most recent fleet state.</returns>
    public FleetState? GetFleetState();

    /// <summary>
    /// Gets the kingpin description.
    /// </summary>
    /// <param name="ipAddress">The IP address of the kingpin.</param>
    /// <returns>A task that represents the asynchronous operation. The task result contains the kingpin description.</returns>
    public string? GetKingpinDescription(string ipAddress);

    /// <summary>
    /// Gets the kingpin description asynchronously.
    /// </summary>
    /// <param name="ipAddress">The IP address of the kingpin.</param>
    /// <returns>A task that represents the asynchronous operation. The task result contains the kingpin description.</returns>
    public Task<string?> GetKingpinDescriptionAsync(string ipAddress);

    /// <summary>
    /// Removes a vehicle.
    /// </summary>
    /// <param name="ipAddress">The IP address of the vehicle to remove.</param>
    /// <returns>A task that represents the asynchronous operation. The task result contains the success status of the operation.</returns>
    public bool RemoveVehicle(string ipAddress);

    /// <summary>
    /// Removes a vehicle asynchronously.
    /// </summary>
    /// <param name="ipAddress">The IP address of the vehicle to remove.</param>
    /// <returns>A task that represents the asynchronous operation. The task result contains the success status of the operation.</returns>
    public Task<bool> RemoveVehicleAsync(string ipAddress);

    /// <summary>
    /// Sets the fleet state.
    /// </summary>
    /// <param name="controllerState">The controller state to set.</param>
    /// <returns>A task that represents the asynchronous operation. The task result contains the success status of the operation.</returns>
    public bool SetFleetState(VehicleControllerState controllerState);

    /// <summary>
    /// Sets the fleet state asynchronously.
    /// </summary>
    /// <param name="controllerState">The controller state to set.</param>
    /// <returns>A task that represents the asynchronous operation. The task result contains the success status of the operation.</returns>
    public Task<bool> SetFleetStateAsync(VehicleControllerState controllerState);

    /// <summary>
    /// Sets the frozen state of the fleet.
    /// </summary>
    /// <param name="frozenState">The frozen state to set.</param>
    /// <returns>A task that represents the asynchronous operation. The task result contains the generic result of the operation.</returns>
    public bool SetFrozenState(FrozenState frozenState);

    /// <summary>
    /// Sets the frozen state of the fleet asynchronously.
    /// </summary>
    /// <param name="frozenState">The frozen state to set.</param>
    /// <returns>A task that represents the asynchronous operation. The task result contains the generic result of the operation.</returns>
    public Task<bool> SetFrozenStateAsync(FrozenState frozenState);

    /// <summary>
    /// Sets the kingpin state.
    /// </summary>
    /// <param name="ipAddress">The IP address of the kingpin.</param>
    /// <param name="controllerState">The controller state to set.</param>
    /// <returns>A task that represents the asynchronous operation. The task result contains the success status of the operation.</returns>
    public bool SetKingpinState(string ipAddress, VehicleControllerState controllerState);

    /// <summary>
    /// Sets the kingpin state asynchronously.
    /// </summary>
    /// <param name="ipAddress">The IP address of the kingpin.</param>
    /// <param name="controllerState">The controller state to set.</param>
    /// <returns>A task that represents the asynchronous operation. The task result contains the success status of the operation.</returns>
    public Task<bool> SetKingpinStateAsync(string ipAddress, VehicleControllerState controllerState);

    /// <summary>
    /// Sets the pose of a vehicle.
    /// </summary>
    /// <param name="ipAddress">The IP address of the vehicle.</param>
    /// <param name="pose">The new pose of the vehicle.</param>
    /// <returns>A task that represents the asynchronous operation. The task result contains the success status of the operation.</returns>
    public bool SetPose(string ipAddress, PoseDto pose);

    /// <summary>
    /// Sets the pose of a vehicle asynchronously.
    /// </summary>
    /// <param name="ipAddress">The IP address of the vehicle.</param>
    /// <param name="pose">The new pose of the vehicle.</param>
    /// <returns>A task that represents the asynchronous operation. The task result contains the success status of the operation.</returns>
    public Task<bool> SetPoseAsync(string ipAddress, PoseDto pose);

    /// <summary>
    /// Unsubscribe from fleet state updates.
    /// </summary>
    public void Unsubscribe();

    /// <summary>
    /// Gets robot state transitions in [fromUtc, toUtc), newest first. Limit must be 1..1000.
    /// </summary>
    /// <returns>The results, or null when an exception is suppressed.</returns>
    public IEnumerable<RobotEventDto>? GetRobotEvents(string ipAddress, DateTimeOffset fromUtc, DateTimeOffset toUtc, RobotEventKind kind = RobotEventKind.Unspecified, int offset = 0, int limit = 100);

    /// <summary>
    /// Gets robot state transitions in [fromUtc, toUtc), newest first. Limit must be 1..1000.
    /// </summary>
    /// <returns>The results, or null when an exception is suppressed.</returns>
    public Task<IEnumerable<RobotEventDto>?> GetRobotEventsAsync(string ipAddress, DateTimeOffset fromUtc, DateTimeOffset toUtc, RobotEventKind kind = RobotEventKind.Unspecified, int offset = 0, int limit = 100);

    /// <summary>
    /// Gets robot event counts across [fromUtc, toUtc), independent of pagination.
    /// </summary>
    /// <returns>The results, or null when an exception is suppressed.</returns>
    public IEnumerable<RobotEventCountDto>? GetRobotEventCounts(string ipAddress, DateTimeOffset fromUtc, DateTimeOffset toUtc, RobotEventKind kind = RobotEventKind.Unspecified);

    /// <summary>
    /// Gets robot event counts across [fromUtc, toUtc), independent of pagination.
    /// </summary>
    /// <returns>The results, or null when an exception is suppressed.</returns>
    public Task<IEnumerable<RobotEventCountDto>?> GetRobotEventCountsAsync(string ipAddress, DateTimeOffset fromUtc, DateTimeOffset toUtc, RobotEventKind kind = RobotEventKind.Unspecified);

    /// <summary>
    /// Resets the specified vehicle.
    /// </summary>
    /// <returns>True on success; false on a service failure or suppressed exception.</returns>
    public bool ResetVehicle(string ipAddress);

    /// <summary>
    /// Resets the specified vehicle.
    /// </summary>
    /// <returns>True on success; false on a service failure or suppressed exception.</returns>
    public Task<bool> ResetVehicleAsync(string ipAddress);
}
