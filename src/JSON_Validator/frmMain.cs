using System.Text.Json;
using static System.Windows.Forms.Design.AxImporter;

namespace JSON_Validator
{
    public partial class frmMain : Form
    {
        public frmMain()
        {
            InitializeComponent();
        }

        private void btnValidate_Click(object sender, EventArgs e)
        {
            string src = txtJson.Text;
            string result = "";
            var options = new JsonSerializerOptions
            {
                WriteIndented = true,
                AllowTrailingCommas = true,
                ReadCommentHandling = JsonCommentHandling.Skip,
                IndentCharacter = ' ',
                IndentSize = 4,
            };

            try {
                using (JsonDocument doc = JsonDocument.Parse(src))
                {
                    result = JsonSerializer.Serialize(doc.RootElement, options);
                    txtJson.Text = result;
                    OutputMsg("Validation and Formatting Succeeded!");
                }
            }
            catch (JsonException ex) 
            {
                OutputErrMsg("Validation and Formatting Failed! => \r\n" + ex.Message);
            }
        }

        private void OutputMsg(string msg) 
        {
            txtMsg.Text = msg;
            txtMsg.ForeColor = Color.Blue;
        }
        private void OutputErrMsg(string msg) 
        {
            txtMsg.Text = msg;
            txtMsg.ForeColor = Color.Red;
        }
    }
}
