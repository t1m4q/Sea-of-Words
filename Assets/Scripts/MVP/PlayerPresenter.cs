using UnityEngine;

public class PlayerPresenter
{
    private PlayerView _playerView;
    private PlayerModel _playerModel;

    public PlayerPresenter(PlayerView view, PlayerModel model)
    {
        _playerView = view;
        _playerModel = model;
    }
}
