using System;
using System.Collections.ObjectModel;
using Avalonia;
using ReactiveUI;

namespace LaboratoryWorkFour.Models;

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
            if (_deepNotSet)
            {
                Bounds = value;
            }
            else if (_maxBounds.Intersects(Bounds))
            {
                Bounds = value;
            }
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

    public void Update(double deltaTime)
    {
        foreach (var bathyscaphe in _bathyscaphes)
        {
            bathyscaphe.Update(deltaTime);
        }
    }

    public void AddBathyscaphe()
    {
        BathyscapheModel addedResult = new BathyscapheModel(_bounds.Center, this, 100);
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
}