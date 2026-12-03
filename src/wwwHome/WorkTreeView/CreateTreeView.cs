using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.WebSockets;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace wwwHome.WorkTreeView
{
    public class CreateTreeView
    {        
        TreeView treeView1 = new TreeView();
        //////////////////////////Инициализация дерева//////////////////////////
        public TreeView CreateTreeLast()
        {
            

            var tree = new TreeView();
            treeView1.Nodes.Clear();
            DirectoryInfo dir = new DirectoryInfo(Path.GetDirectoryName(Assembly.GetEntryAssembly().Location) + @"\Программы\"); Get_child_dirsLast(tree, dir, null);

            foreach (TreeNode node in tree.Nodes)
            {
                treeView1.Nodes.Add(node);
            }
            //treeView1.TreeViewNodeSorter = new MySortClass();
            //treeView1.TreeViewNodeSorter = new AlphanumericComparer();
            treeView1.Sort();
            return treeView1;
            //tree = null;
        }

        public Color Tree_Color_pdf = Color.Black;
        public Color Tree_Color_ppsx = Color.Black;
        public Color Tree_Color_doc = Color.Black;
        public Color Tree_Color_rtf = Color.Blue;

        private void Get_child_dirsLast(TreeView tree, DirectoryInfo dir_info, TreeNode parent_node)
        {
            foreach (DirectoryInfo dir in dir_info.GetDirectories())
            {
                try
                {
                    TreeNode child_node = new TreeNode(dir.Name)
                    {
                        ImageIndex = 17,
                        SelectedImageIndex = 27,
                        ForeColor = Color.Black,
                        NodeFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)))
                    };
                    if (parent_node != null)
                        parent_node.Nodes.Add(child_node);
                    else
                        tree.Nodes.Add(child_node);
                    Get_child_dirs(dir, child_node);   //Рекурсивный вызов функции
                    //dir = Directory.GetDirectories(First_puth, "*.*", SearchOption.TopDirectoryOnly);
                    var dirImages = new DirectoryInfo(dir.FullName);
                    var files = dirImages.GetFiles("*.rtf*", SearchOption.TopDirectoryOnly);
                    if (files.Length > 0)
                    {
                        child_node.Nodes.Add("Программы (расширение: *.rtf)");
                        child_node.Nodes[child_node.Nodes.Count - 1].ImageIndex = 23;
                        child_node.Nodes[child_node.Nodes.Count - 1].SelectedImageIndex = 34;
                        child_node.Nodes[child_node.Nodes.Count - 1].ForeColor = Color.Purple;
                        foreach (var flileInfo in files)
                        {
                            try
                            {
                                TreeNode tn_new = child_node.Nodes[child_node.Nodes.Count - 1];
                                tn_new.Nodes.Add(new TreeNode(Path.GetFileNameWithoutExtension(flileInfo.FullName)));
                                tn_new.Nodes[tn_new.Nodes.Count - 1].Tag = flileInfo.FullName;
                                tn_new.Nodes[tn_new.Nodes.Count - 1].ImageIndex = 25;
                                tn_new.Nodes[tn_new.Nodes.Count - 1].SelectedImageIndex = 33;
                                //treeWriteSetting(flileInfo.FullName, "");
                                //////props.TreeWriteSetting(flileInfo.FullName, "", dT);
                                ///Изменение цвета для определенного вида файла
                                if (Path.GetExtension(flileInfo.FullName).Contains(".rtf"))
                                    tn_new.Nodes[tn_new.Nodes.Count - 1].ForeColor = Tree_Color_rtf; // Color.Brown;
                                ///Изменение цвета для определенного вида файла
                            }
                            catch (Exception un_ex)
                            {
                                MessageBox.Show("Ошибка при чтении файла" + "\n" + un_ex.Message);
                                continue;
                            }
                        }
                    }
                    files = dirImages.GetFiles("*.txt*", SearchOption.TopDirectoryOnly);
                    if (files.Length > 0)
                    {
                        child_node.Nodes.Add("Программы (расширение: *.txt)");
                        child_node.Nodes[child_node.Nodes.Count - 1].ImageIndex = 23;
                        child_node.Nodes[child_node.Nodes.Count - 1].SelectedImageIndex = 34;
                        child_node.Nodes[child_node.Nodes.Count - 1].ForeColor = Color.Purple;
                        foreach (var flileInfo in files)
                        {
                            try
                            {
                                TreeNode tn_new = child_node.Nodes[child_node.Nodes.Count - 1];
                                tn_new.Nodes.Add(new TreeNode(Path.GetFileNameWithoutExtension(flileInfo.FullName)));
                                tn_new.Nodes[tn_new.Nodes.Count - 1].Tag = flileInfo.FullName;
                                tn_new.Nodes[tn_new.Nodes.Count - 1].ImageIndex = 25;
                                tn_new.Nodes[tn_new.Nodes.Count - 1].SelectedImageIndex = 33;
                                //treeWriteSetting(flileInfo.FullName, "");
                                ///////props.TreeWriteSetting(flileInfo.FullName, "", dT);
                            }
                            catch (Exception un_ex)
                            {
                                MessageBox.Show("Ошибка при чтении файла" + "\n" + un_ex.Message);
                                continue;
                            }
                        }
                    }
                    files = dirImages.GetFiles("*.cs*", SearchOption.TopDirectoryOnly);
                    if (files.Length > 0)
                    {
                        child_node.Nodes.Add("Программы (расширение: *.cs)");
                        child_node.Nodes[child_node.Nodes.Count - 1].ImageIndex = 23;
                        child_node.Nodes[child_node.Nodes.Count - 1].SelectedImageIndex = 34;
                        child_node.Nodes[child_node.Nodes.Count - 1].ForeColor = Color.Purple;
                        foreach (var flileInfo in files)
                        {
                            try
                            {
                                TreeNode tn_new = child_node.Nodes[child_node.Nodes.Count - 1];
                                tn_new.Nodes.Add(new TreeNode(Path.GetFileNameWithoutExtension(flileInfo.FullName)));
                                tn_new.Nodes[tn_new.Nodes.Count - 1].Tag = flileInfo.FullName;
                                tn_new.Nodes[tn_new.Nodes.Count - 1].ImageIndex = 25;
                                tn_new.Nodes[tn_new.Nodes.Count - 1].SelectedImageIndex = 33;
                                //treeWriteSetting(flileInfo.FullName, "");
                                //////////props.TreeWriteSetting(flileInfo.FullName, "", dT);
                            }
                            catch (Exception un_ex)
                            {
                                MessageBox.Show("Ошибка при чтении файла" + "\n" + un_ex.Message);
                                continue;
                            }
                        }
                    }
                    files = dirImages.GetFiles("*.exe*", SearchOption.TopDirectoryOnly);
                    if (files.Length > 0)
                    {
                        child_node.Nodes.Add("Выполняемые программы (расширение: *.exe)");
                        child_node.Nodes[child_node.Nodes.Count - 1].ImageIndex = 38;
                        child_node.Nodes[child_node.Nodes.Count - 1].SelectedImageIndex = 38;
                        child_node.Nodes[child_node.Nodes.Count - 1].ForeColor = Color.Purple;
                        foreach (var flileInfo in files)
                        {
                            try
                            {
                                TreeNode tn_new = child_node.Nodes[child_node.Nodes.Count - 1];
                                tn_new.Nodes.Add(new TreeNode(Path.GetFileNameWithoutExtension(flileInfo.FullName)));
                                tn_new.Nodes[tn_new.Nodes.Count - 1].Tag = flileInfo.FullName;
                                tn_new.Nodes[tn_new.Nodes.Count - 1].ImageIndex = 39;
                                tn_new.Nodes[tn_new.Nodes.Count - 1].SelectedImageIndex = 40;
                                //treeWriteSetting(flileInfo.FullName, "");
                                /////////////props.TreeWriteSetting(flileInfo.FullName, "", dT);
                            }
                            catch (Exception un_ex)
                            {
                                MessageBox.Show("Ошибка при чтении файла" + "\n" + un_ex.Message);
                                continue;
                            }
                        }
                    }

                    //HashSet<string> extensiоns = new HashSet<string> { ".pps", ".ppsx", ".ppsm" };
                    //////////////////////ИСПРАВЛЕНИЯ 2017.10.09//////////////////////
                    //////////////////////ИСПРАВЛЕНИЯ 2017.10.09//////////////////////
                    //////////////////////ИСПРАВЛЕНИЯ 2017.10.09//////////////////////
                    HashSet<string> extensiоns = new HashSet<string> { ".pps", ".ppsx", ".ppsm", ".docx", ".doc", ".pdf" };
                    //////////////////////ИСПРАВЛЕНИЯ 2017.10.09//////////////////////
                    //////////////////////ИСПРАВЛЕНИЯ 2017.10.09//////////////////////
                    //////////////////////ИСПРАВЛЕНИЯ 2017.10.09//////////////////////
                    files = dirImages.GetFiles().Where(f => extensiоns.Contains(f.Extension.ToLower())).ToArray();
                    if (files.Length > 0)
                    {
                        //child_node.Nodes.Add("Презентации (расширение: *.pps, *.ppsx, *.ppsm)");
                        //////////////////////ИСПРАВЛЕНИЯ 2017.10.09//////////////////////
                        //////////////////////ИСПРАВЛЕНИЯ 2017.10.09//////////////////////
                        //////////////////////ИСПРАВЛЕНИЯ 2017.10.09//////////////////////
                        child_node.Nodes.Add("Презентации (расширение: *.pps, *.ppsx, *.ppsm, *.docx, *.doc, *.pdf)");
                        //////////////////////ИСПРАВЛЕНИЯ 2017.10.09//////////////////////
                        //////////////////////ИСПРАВЛЕНИЯ 2017.10.09//////////////////////
                        //////////////////////ИСПРАВЛЕНИЯ 2017.10.09//////////////////////
                        child_node.Nodes[child_node.Nodes.Count - 1].ImageIndex = 43;
                        child_node.Nodes[child_node.Nodes.Count - 1].SelectedImageIndex = 43;
                        child_node.Nodes[child_node.Nodes.Count - 1].ForeColor = Color.Purple;
                        foreach (var flileInfo in files)
                        {
                            try
                            {
                                TreeNode tn_new = child_node.Nodes[child_node.Nodes.Count - 1];
                                //tn_new.Nodes.Add(new TreeNode(Path.GetFileNameWithoutExtension(flileInfo.FullName)));
                                //Path.GetFileNameWithoutExtension
                                tn_new.Nodes.Add(new TreeNode(Path.GetFileNameWithoutExtension(flileInfo.Name)));
                                tn_new.Nodes[tn_new.Nodes.Count - 1].Tag = flileInfo.FullName;
                                tn_new.Nodes[tn_new.Nodes.Count - 1].ImageIndex = 41;
                                tn_new.Nodes[tn_new.Nodes.Count - 1].SelectedImageIndex = 42;
                                //treeWriteSetting(flileInfo.FullName, "");
                                ///////////props.TreeWriteSetting(flileInfo.FullName, "", dT);
                                ///Изменение цвета для определенного вида файла
                                if (Path.GetExtension(flileInfo.FullName).Contains("pdf"))
                                    tn_new.Nodes[tn_new.Nodes.Count - 1].ForeColor = Tree_Color_pdf; // Color.Brown;
                                ///Изменение цвета для определенного вида файла
                                if (Path.GetExtension(flileInfo.FullName).Contains(".ppsx"))
                                {
                                    tn_new.Nodes[tn_new.Nodes.Count - 1].ForeColor = Tree_Color_ppsx;//Color.Red; //Color.DarkCyan;
                                    tn_new.Nodes[tn_new.Nodes.Count - 1].NodeFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
                                }
                                ///Изменение цвета для определенного вида файла
                                if (Path.GetExtension(flileInfo.FullName).Contains("doc"))
                                    tn_new.Nodes[tn_new.Nodes.Count - 1].ForeColor = Tree_Color_doc; // Color.Brown;
                                ///Изменение цвета для определенного вида файла
                                ///Изменение цвета для определенного вида файла
                                if (Path.GetExtension(flileInfo.FullName).Contains(".rtf"))
                                    tn_new.Nodes[tn_new.Nodes.Count - 1].ForeColor = Tree_Color_rtf; // Color.Brown;
                                ///Изменение цвета для определенного вида файла
                            }
                            catch (Exception un_ex)
                            {
                                MessageBox.Show("Ошибка при чтении файла" + "\n" + un_ex.Message);
                                continue;
                            }
                        }
                    }
                    //////WriteSetting();
                }
                catch (UnauthorizedAccessException un_ex)
                {
                    MessageBox.Show("Ошибка при чтении файлаиз директории" + un_ex.Message);
                    continue;
                }
            }
        }

        private void Get_child_dirs(DirectoryInfo dir_info, TreeNode parent_node)
        {
            foreach (DirectoryInfo dir in dir_info.GetDirectories())
            {
                try
                {
                    TreeNode child_node = new TreeNode(dir.Name)
                    {
                        ImageIndex = 17,
                        SelectedImageIndex = 27,
                        ForeColor = Color.Blue,
                        NodeFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)))
                    };
                    if (parent_node != null)
                        parent_node.Nodes.Add(child_node);
                    else
                        treeView1.Nodes.Add(child_node);
                    Get_child_dirs(dir, child_node);   //Рекурсивный вызов функции
                    //dir = Directory.GetDirectories(First_puth, "*.*", SearchOption.TopDirectoryOnly);
                    var dirImages = new DirectoryInfo(dir.FullName);
                    var files = dirImages.GetFiles("*.rtf*", SearchOption.TopDirectoryOnly);
                    if (files.Length > 0)
                    {
                        child_node.Nodes.Add("Программы (расширение: *.rtf)");
                        child_node.Nodes[child_node.Nodes.Count - 1].ImageIndex = 23;
                        child_node.Nodes[child_node.Nodes.Count - 1].SelectedImageIndex = 34;
                        child_node.Nodes[child_node.Nodes.Count - 1].ForeColor = Color.Purple;
                        foreach (var flileInfo in files)
                        {
                            try
                            {
                                TreeNode tn_new = child_node.Nodes[child_node.Nodes.Count - 1];
                                tn_new.Nodes.Add(new TreeNode(Path.GetFileNameWithoutExtension(flileInfo.FullName)));
                                tn_new.Nodes[tn_new.Nodes.Count - 1].Tag = flileInfo.FullName;
                                tn_new.Nodes[tn_new.Nodes.Count - 1].ImageIndex = 25;
                                tn_new.Nodes[tn_new.Nodes.Count - 1].SelectedImageIndex = 33;
                                //treeWriteSetting(flileInfo.FullName, "");
                                ////////////props.TreeWriteSetting(flileInfo.FullName, "", dT);
                                ///Изменение цвета для определенного вида файла
                                if (Path.GetExtension(flileInfo.FullName).Contains(".rtf"))
                                    tn_new.Nodes[tn_new.Nodes.Count - 1].ForeColor = Tree_Color_rtf; // Color.Brown;
                                ///Изменение цвета для определенного вида файла
                            }
                            catch (Exception un_ex)
                            {
                                MessageBox.Show("Ошибка при чтении файла" + "\n" + un_ex.Message);
                                continue;
                            }
                        }
                    }
                    files = dirImages.GetFiles("*.txt*", SearchOption.TopDirectoryOnly);
                    if (files.Length > 0)
                    {
                        child_node.Nodes.Add("Программы (расширение: *.txt)");
                        child_node.Nodes[child_node.Nodes.Count - 1].ImageIndex = 23;
                        child_node.Nodes[child_node.Nodes.Count - 1].SelectedImageIndex = 34;
                        child_node.Nodes[child_node.Nodes.Count - 1].ForeColor = Color.Purple;
                        foreach (var flileInfo in files)
                        {
                            try
                            {
                                TreeNode tn_new = child_node.Nodes[child_node.Nodes.Count - 1];
                                tn_new.Nodes.Add(new TreeNode(Path.GetFileNameWithoutExtension(flileInfo.FullName)));
                                tn_new.Nodes[tn_new.Nodes.Count - 1].Tag = flileInfo.FullName;
                                tn_new.Nodes[tn_new.Nodes.Count - 1].ImageIndex = 25;
                                tn_new.Nodes[tn_new.Nodes.Count - 1].SelectedImageIndex = 33;
                                //treeWriteSetting(flileInfo.FullName, "");
                                //////////props.TreeWriteSetting(flileInfo.FullName, "", dT);
                            }
                            catch (Exception un_ex)
                            {
                                MessageBox.Show("Ошибка при чтении файла" + "\n" + un_ex.Message);
                                continue;
                            }
                        }
                    }
                    files = dirImages.GetFiles("*.cs*", SearchOption.TopDirectoryOnly);
                    if (files.Length > 0)
                    {
                        child_node.Nodes.Add("Программы (расширение: *.cs)");
                        child_node.Nodes[child_node.Nodes.Count - 1].ImageIndex = 23;
                        child_node.Nodes[child_node.Nodes.Count - 1].SelectedImageIndex = 34;
                        child_node.Nodes[child_node.Nodes.Count - 1].ForeColor = Color.Purple;
                        foreach (var flileInfo in files)
                        {
                            try
                            {
                                TreeNode tn_new = child_node.Nodes[child_node.Nodes.Count - 1];
                                tn_new.Nodes.Add(new TreeNode(Path.GetFileNameWithoutExtension(flileInfo.FullName)));
                                tn_new.Nodes[tn_new.Nodes.Count - 1].Tag = flileInfo.FullName;
                                tn_new.Nodes[tn_new.Nodes.Count - 1].ImageIndex = 25;
                                tn_new.Nodes[tn_new.Nodes.Count - 1].SelectedImageIndex = 33;
                                //treeWriteSetting(flileInfo.FullName, "");
                                /////////////props.TreeWriteSetting(flileInfo.FullName, "", dT);
                            }
                            catch (Exception un_ex)
                            {
                                MessageBox.Show("Ошибка при чтении файла" + "\n" + un_ex.Message);
                                continue;
                            }
                        }
                    }
                    files = dirImages.GetFiles("*.exe*", SearchOption.TopDirectoryOnly);
                    if (files.Length > 0)
                    {
                        child_node.Nodes.Add("Выполняемые программы (расширение: *.exe)");
                        child_node.Nodes[child_node.Nodes.Count - 1].ImageIndex = 38;
                        child_node.Nodes[child_node.Nodes.Count - 1].SelectedImageIndex = 38;
                        child_node.Nodes[child_node.Nodes.Count - 1].ForeColor = Color.Purple;
                        foreach (var flileInfo in files)
                        {
                            try
                            {
                                TreeNode tn_new = child_node.Nodes[child_node.Nodes.Count - 1];
                                tn_new.Nodes.Add(new TreeNode(Path.GetFileNameWithoutExtension(flileInfo.FullName)));
                                tn_new.Nodes[tn_new.Nodes.Count - 1].Tag = flileInfo.FullName;
                                tn_new.Nodes[tn_new.Nodes.Count - 1].ImageIndex = 39;
                                tn_new.Nodes[tn_new.Nodes.Count - 1].SelectedImageIndex = 40;
                                //treeWriteSetting(flileInfo.FullName, "");
                                /////////////props.TreeWriteSetting(flileInfo.FullName, "", dT);
                            }
                            catch (Exception un_ex)
                            {
                                MessageBox.Show("Ошибка при чтении файла" + "\n" + un_ex.Message);
                                continue;
                            }
                        }
                    }
                    //files = dirImages.GetFiles("*.exe, *.pps, *.ppsx, *.ppsm", SearchOption.TopDirectoryOnly);
                    /////////////////////Использование нескольких фильтров    Directory.GetFiles//////////////////////////////////////////////
                    //var filteredFiles = Directory.GetFiles(dir.FullName, "*.*").Where(file => file.EndsWith("pps") || file.EndsWith("ppsx")).ToList();

                    ///////string[] extensions = new[] { ".pps", ".ppsx", ".ppsm" };
                    //////files = dirImages.GetFiles().Where(f => extensions.Contains(f.Extension.ToLower())).ToArray();
                    /*
                    files = new string[] { "*.pps", "*.ppsx", "*.ppsm" }
                        .SelectMany(i => dirImages.GetFiles(i, SearchOption.TopDirectoryOnly))
                        .Distinct().ToArray();
                     */
                    //files = Directory.GetFiles(dir.FullName, "*.*").Where(file => file.EndsWith("pps") || file.EndsWith("ppsx")).ToArray();
                    // int i = 0;
                    //if (filteredFiles.Count > 0)
                    //    i = filteredFiles.Count ;
                    /////////////////////Использование нескольких фильтров    Directory.GetFiles//////////////////////////////////////////////
                    //files = dirImages.GetFiles("*.exe; *.pps; *.ppsx; *.ppsm", SearchOption.TopDirectoryOnly).
                    //   Where(file => (file.Extension == ".pps") || (file.Extension == ".ppsx")).ToArray(); 
                    //files = dirImages.GetFiles("*.exe, *.pps, *.ppsx, *.ppsm", SearchOption.TopDirectoryOnly);



                    HashSet<string> extensiоns = new HashSet<string> { ".pps", ".ppsx", ".ppsm" };
                    files = dirImages.GetFiles().Where(f => extensiоns.Contains(f.Extension.ToLower())).ToArray();
                    if (files.Length > 0)
                    {
                        child_node.Nodes.Add("Презентации (расширение: *.pps, *.ppsx, *.ppsm)");
                        child_node.Nodes[child_node.Nodes.Count - 1].ImageIndex = 43;
                        child_node.Nodes[child_node.Nodes.Count - 1].SelectedImageIndex = 43;
                        child_node.Nodes[child_node.Nodes.Count - 1].ForeColor = Color.Purple;
                        foreach (var flileInfo in files)
                        {
                            try
                            {
                                TreeNode tn_new = child_node.Nodes[child_node.Nodes.Count - 1];
                                //tn_new.Nodes.Add(new TreeNode(Path.GetFileNameWithoutExtension(flileInfo.FullName)));
                                //Path.GetFileNameWithoutExtension
                                tn_new.Nodes.Add(new TreeNode(Path.GetFileNameWithoutExtension(flileInfo.Name)));
                                tn_new.Nodes[tn_new.Nodes.Count - 1].Tag = flileInfo.FullName;
                                tn_new.Nodes[tn_new.Nodes.Count - 1].ImageIndex = 41;
                                tn_new.Nodes[tn_new.Nodes.Count - 1].SelectedImageIndex = 42;
                                //treeWriteSetting(flileInfo.FullName, "");
                                /////////////props.TreeWriteSetting(flileInfo.FullName, "", dT);
                            }
                            catch (Exception un_ex)
                            {
                                MessageBox.Show("Ошибка при чтении файла" + "\n" + un_ex.Message);
                                continue;
                            }
                        }
                    }
                    ///////WriteSetting();
                }
                catch (UnauthorizedAccessException un_ex)
                {
                    MessageBox.Show("Ошибка при чтении файла из директории" + un_ex.Message);
                    continue;
                }
            }
        }

        //////////////////////////Инициализация дерева//////////////////////////

    }
}

/// <summary>
/// Класс для сортировки буквенно-цифровых значений
/// </summary>
public class AlphanumericComparer : System.Collections.IComparer
{
    [DllImport("shlwapi.dll", CharSet = CharSet.Unicode)]
    static extern int StrCmpLogicalW(string s1, string s2);

    public int Compare(string x, string y) => StrCmpLogicalW(x, y);
    public int Compare(object x, object y)
       => StrCmpLogicalW(x.ToString(), y.ToString());
}

////////////////////////////////Класс для сортировки: TreeVeiw ////////////////////////////////////////////////
