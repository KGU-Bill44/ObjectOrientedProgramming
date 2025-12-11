using System;
using System.Collections.ObjectModel;
using System.Net.Sockets;
using Avalonia;
using Avalonia.Threading;
using ReactiveUI;

namespace LaboratoryWorkEight.Server.Models;

public class OceanWorldModel : ReactiveObject, IUpdatable
{
    private ObservableCollection<BathyscapheModel> _bathyscaphes;
    private Rect _bounds;
    private Rect _maxBounds;
    private BathyscapheModel _selectedBathyscaphe;
    private bool _deepNotSet;

    public OceanWorldModel()
    {
        Bathyscaphes = new ObservableCollection<BathyscapheModel>();
        this.WhenAnyValue(o => o.SelectedBathyscaphe.Deep)
            .Subscribe(OnNextDeep);
        this.WhenAnyValue(o => o.SelectedBathyscaphe.InstantaneousSpeed)
            .Subscribe(OnNextInstantaneousSpeed);
        _deepNotSet = true;
    }

    public ObservableCollection<BathyscapheModel> Bathyscaphes
    {
        get => _bathyscaphes;
        private set => this.RaiseAndSetIfChanged(ref _bathyscaphes, value);
    }

    public Rect Bounds
    {
        get => _bounds;
        set
        {
            foreach (var bathyscaphe in _bathyscaphes)
            {
                bathyscaphe.FixRegion(value, _bounds);
            }

            this.RaiseAndSetIfChanged(ref _bounds, value);
            this.RaisePropertyChanged(nameof(Deep));
        }
    }

    public Rect MaxBounds
    {
        get => _maxBounds;
        set
        {
            this.RaiseAndSetIfChanged(ref _maxBounds, value);
            Bounds = _deepNotSet ? value : value.WithY(0).Intersect(Bounds);
        }
    }

    public double Deep
    {
        get => _bounds.Height;
        set
        {
            Bounds = Bounds.WithHeight(Math.Clamp(value, 150, MaxBounds.Height));
            _deepNotSet = false;
        }
    }

    public BathyscapheModel SelectedBathyscaphe
    {
        get => _selectedBathyscaphe;
        private set => this.RaiseAndSetIfChanged(ref _selectedBathyscaphe, value);
    }

    public BathyscapheServer BathyscapheServer { get; set; }

    public void Update(double deltaTime)
    {
        foreach (var bathyscaphe in _bathyscaphes)
        {
            bathyscaphe.Update(deltaTime);
        }
    }

    public void AddBathyscaphe()
    {
        BathyscapheModel addedResult = new BathyscapheModel(_bounds.Center, this);
        addedResult
            .WhenAnyValue(m => m.IsSelected)
            .Subscribe(_ =>
            {
                if (SelectedBathyscaphe != null && SelectedBathyscaphe != addedResult)
                {
                    SelectedBathyscaphe.UnSelect();
                }

                SelectedBathyscaphe = addedResult;
            });
        addedResult.Select();
        _bathyscaphes.Add(addedResult);
    }

    public void SelectNext()
    {
        if (Bathyscaphes.Count == 0) return;
        int nextBathyscapheIndex = Bathyscaphes.IndexOf(SelectedBathyscaphe) + 1;
        if (Bathyscaphes.Count == nextBathyscapheIndex)
        {
            Bathyscaphes[0].Select();
        }
        else
        {
            Bathyscaphes[nextBathyscapheIndex].Select();
        }
    }

    public void DeepMinus(double minused)
    {
        AddDeep(-minused);
    }

    public void AddDeep(double added)
    {
        Deep += added;
    }

    public void ExeQuery(Socket socket, int code, params double[] arguments)
    {
        Dispatcher.UIThread.Invoke(() =>
        {
            switch (code)
            {
                case 1:
                    AddBathyscaphe();
                    break;
                case 2:
                    Bathyscaphes[(int)arguments[0]].Select();
                    break;
                case 3:
                    SelectNext();
                    break;
                case 4:
                    AddDeep(arguments[0]);
                    break;
                case 5:
                {
                    if (arguments[0] > 0)
                    {
                        SelectedBathyscaphe.Diving();
                    }
                    else
                    {
                        SelectedBathyscaphe.Ascent();
                    }

                    break;
                }
                case 6:
                {
                    if (arguments[0] > 0)
                    {
                        SelectedBathyscaphe.Right();
                    }
                    else
                    {
                        SelectedBathyscaphe.Left();
                    }

                    break;
                }
                case 7:
                    _bathyscaphes.Remove(SelectedBathyscaphe);
                    SelectNext();
                    break;
            }
        });
    }

    private void OnNextDeep(double obj)
    {
        BathyscapheServer.SendAsync(1, obj);
    }

    private void OnNextInstantaneousSpeed(double obj)
    {
        BathyscapheServer.SendAsync(2, obj);
    }
}