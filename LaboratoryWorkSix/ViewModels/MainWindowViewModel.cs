using System.Collections.ObjectModel;
using LaboratoryWorkSix.Models;

namespace LaboratoryWorkSix.ViewModels;

public class MainWindowViewModel : ViewModelBase
{
    private TreeModel _tree;
    private ObservableCollection<BirdModel> _birds = new ObservableCollection<BirdModel>();
    private FeedingTroughModel _trough;

    public TreeModel Tree => _tree;

    public ObservableCollection<BirdModel> Birds => _birds;

    public FeedingTroughModel Trough => _trough;
}