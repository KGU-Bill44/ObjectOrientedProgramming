using System.Collections.ObjectModel;
using LaboratoryWorkSix.Models;

namespace LaboratoryWorkSix.ViewModels;

public class MainWindowViewModel : ViewModelBase
{
    private TreeModel _tree;
    private FeedingTroughModel _trough;
    private ObservableCollection<BirdModel> _birds = new ObservableCollection<BirdModel>();

    public MainWindowViewModel()
    {
        _tree = new TreeModel();
        _trough = new FeedingTroughModel();
    }

    public TreeModel Tree => _tree;

    public ObservableCollection<BirdModel> Birds => _birds;

    public FeedingTroughModel Trough => _trough;
}