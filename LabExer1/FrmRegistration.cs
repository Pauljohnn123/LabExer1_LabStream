using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LabExer1
{
    public partial class FrmRegistration : Form
    {
        public static string SetFileName;
        public FrmRegistration()
        {
            InitializeComponent();
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            

            string getStuNo = "Student No.: "+ txtStudent.Text;
            string getFullName ="Full Name: " + txtLastN.Text + ", " + txtFirstN.Text + ", " + txtMI.Text + ".";
            string getCourse = "Program: " + cmbProgram.Text;
            string getGender = "Gender: " + cmbGender.Text;
            string getAge = "Age: " + txtAge.Text;
            string getBirthDate = "Birthday: " + dtpBday.Text;
            string contactNo = "Contact No: " + txtContact.Text;

            SetFileName = txtStudent.Text + ".txt";

            string docPath = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);

            using (StreamWriter outputFile = new StreamWriter(Path.Combine(docPath, FrmRegistration.SetFileName)))
            {
                outputFile.WriteLine(getStuNo);
                outputFile.WriteLine(getFullName);
                outputFile.WriteLine(getCourse);
                outputFile.WriteLine(getGender);
                outputFile.WriteLine(getAge);
                outputFile.WriteLine(getBirthDate);
                outputFile.WriteLine(contactNo);
                Console.WriteLine(getStuNo);
                Console.WriteLine(getFullName);
                Console.WriteLine(getCourse);
                Console.WriteLine(getGender);
                Console.WriteLine(getAge);
                Console.WriteLine(getBirthDate);
                Console.WriteLine(contactNo);

            }

            
            MessageBox.Show("Registration Successful!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.Close();
        }
    }
}
