using LogSeriallog;
using Microsoft.Extensions.Logging;
using wwwHome.WorkTreeView;

namespace wwwHome
{
    public partial class MF : Form
    {
        public const string Ver = "[2026.05.30]"; //Номер версии

        public MF()
        {
            InitializeComponent();
            var _logger = new LoggerSlog().Create();
            _logger.LogWarning("Start Application...");
            _logger.LogInformation("Stop Application...");
            var createTreeView = new CreateTreeView();
            var treeView = createTreeView.CreateTreeLast();
            treeView1.Nodes.Clear(); 
            foreach (TreeNode node in treeView.Nodes)
            {
                treeView1.Nodes.Add(node);
            }
            //treeView1.TreeViewNodeSorter = new MySortClass();
            treeView1.TreeViewNodeSorter = new AlphanumericComparer();
            //treeView1.Sort();
        }
    }
}
