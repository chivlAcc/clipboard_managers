using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using Newtonsoft.Json;
using System.IO;

namespace clipboard_managers
{
    public partial class Form1 : Form
    {
        private void AddNewUserControl()
        {
            var control = new UserControl1();
            control.AddClicked += (s, e) => AddNewUserControl();
            control.DeleteClicked += (s, e) => ConfirmDelete(control);
            control.StateChanged += (s, e) => SaveAllUserControls();
            flowLayoutPanel1.Controls.Add(control);
        }


        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            string path = Path.Combine(Application.StartupPath, "usercontrols.json");
            if (!File.Exists(path))
            {
                AddNewUserControl();
            }
            LoadAllUserControls();

        }

        private void ConfirmDelete(UserControl1 control)
        {

            if (flowLayoutPanel1.Controls.Count == 1)
            {
                MessageBox.Show("Error: You cannot delete the last item. At least one must remain to continue.",
                                "Deletion Error",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
                return;
            }


            var result = MessageBox.Show("Are you sure you want to delete this item?",
                                          "Confirm Delete",
                                          MessageBoxButtons.YesNo,
                                          MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                flowLayoutPanel1.Controls.Remove(control);
                control.Dispose();
            }
        }

        private void SaveAllUserControls()
        {
            List<UserControl1State> states = new List<UserControl1State>();
            string path = Path.Combine(Application.StartupPath, "usercontrols.json");

            foreach (UserControl1 uc in flowLayoutPanel1.Controls.OfType<UserControl1>())
            {
                states.Add(new UserControl1State
                {
                    TextBoxContent = uc.GetTextBoxContent(),
                    BackColorArgb = uc.GetBackColor().ToArgb()
                });
            }

            string json = JsonConvert.SerializeObject(states, Formatting.Indented);
            File.WriteAllText(path, json);
        }

        private void LoadAllUserControls()
        {
            string path = Path.Combine(Application.StartupPath, "usercontrols.json");
            if (!File.Exists(path)) return;

            try
            {
                string json = File.ReadAllText(path);
                var states = JsonConvert.DeserializeObject<List<UserControl1State>>(json);
                flowLayoutPanel1.Controls.Clear();

                foreach (var state in states)
                {
                    var uc = new UserControl1();
                    uc.SetTextBoxContent(state.TextBoxContent);
                    uc.SetBackColor(Color.FromArgb(state.BackColorArgb));
                    uc.StateChanged += (s, e) => SaveAllUserControls();
                    uc.AddClicked += (s, e) => AddNewUserControl();
                    uc.DeleteClicked += (s, e) => ConfirmDelete(uc);
                    flowLayoutPanel1.Controls.Add(uc);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load user controls: " + ex.Message,
                                "Load Error",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
            }
        }

        public class UserControl1State
        {
            public string TextBoxContent { get; set; }
            public int BackColorArgb { get; set; } 
        }
    }
}
