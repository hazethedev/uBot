using UnityEngine;
using UnityEngine.Events;

[CreateAssetMenu(menuName = "Event Channels/In Game Event Channel")]
public class InGameEventChannel : ScriptableObject
{
    public UnityAction GameStartedEvent;
    public UnityAction LevelStartedEvent;
    public UnityAction LevelAccomplishedEvent;
    public UnityAction LevelFailedEvent;
    public UnityAction<GameState, GameState> GameStateChangedEvent;

    public UnityAction<int> MoneyUpdatedEvent;

    public UnityAction TorpedoLaunchedEvent;
    public UnityAction SlotItemRelesedEvent;

    public void RaiseGameStartedEvent() => GameStartedEvent?.Invoke();
    public void RaiseLevelStartedEvent() => LevelStartedEvent?.Invoke();
    public void RaiseLevelAccomplishedEvent() => LevelAccomplishedEvent?.Invoke();
    public void RaiseLevelFailedEvent() => LevelFailedEvent?.Invoke();
    public void RaiseGameStateChangedEvent(GameState previousState, GameState currentState) => GameStateChangedEvent?.Invoke(previousState, currentState);

    public void RaiseMoneyUpdatedEvent(int updateAmount) => MoneyUpdatedEvent?.Invoke(updateAmount);

    public void RaiseTorpedoLaunchedEvent() => TorpedoLaunchedEvent?.Invoke();
    public void RaiseSlotItemRelesedEvent() => SlotItemRelesedEvent?.Invoke();
}