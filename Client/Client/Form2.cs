using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Client
{
    public partial class Form2 : Form
    {
        Management mng;
        string[] FEC_description;
        string[] UEC_description;
        List<string[]> FEC_disciplines = new List<string[]>();
        List<string[]> UEC_disciplines = new List<string[]>();

        public Form2(string _login)
        {
            InitializeComponent();
            mng = new Management(_login);
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            pictureBox12.Image.RotateFlip(RotateFlipType.Rotate90FlipNone);
            pictureBox1.Image.RotateFlip(RotateFlipType.Rotate90FlipNone);
            pictureBox4.Image.RotateFlip(RotateFlipType.Rotate90FlipNone);
            pictureBox6.Image.RotateFlip(RotateFlipType.Rotate90FlipNone);
            pictureBox8.Image.RotateFlip(RotateFlipType.Rotate90FlipNone);
            try
            {
                string position = mng.GetPosition();
                button23.Visible = false;
                button24.Visible = false;
                switch (position)
                {
                    case "гість":
                        {
                            tabPage17.Parent = null;
                            tabPage1.Parent = null;
                            tabPage2.Parent = null;
                            tabPage3.Parent = null;
                            tabPage12.Parent = null;
                            tabPage9.Parent = null;
                            tabPage10.Parent = null;
                            break;
                        }

                    case "студент":
                        {
                            tabPage17.Parent = null;
                            mng.SetFacultyName();
                            button23.Visible = true;
                            button24.Visible = true;
                            tabPage2.Parent = null;
                            tabPage12.Parent = null;

                            string message = "get_personal_information!" + mng.GetLogin() + ";" + mng.GetPosition();
                            byte[] data = Encoding.Unicode.GetBytes(message);
                            MyStream.GetMyStream().Write(data, 0, data.Length);
                            StringBuilder builder = new StringBuilder();
                            int bytes = 0;
                            while (!message.Contains("give_personal_information!"))
                            {
                                do
                                {
                                    bytes = MyStream.GetMyStream().Read(data, 0, data.Length);
                                    builder.Append(Encoding.Unicode.GetString(data, 0, bytes));
                                }
                                while (MyStream.GetMyStream().DataAvailable);
                                message = builder.ToString();
                                builder.Clear();
                            }
                            string[] arr = message.Split(new char[] { '!' })[1].Split(new char[] { ';' });
                            label1.Text = "ПІБ: " + arr[0];
                            mng.SetName(arr[0]);
                            label2.Text = "Посада: " + mng.GetPosition();
                            label6.Text = "e-mail: " + arr[4];
                            label15.Text = "Телефон: " + arr[5];
                            label16.Text = "Адреса: " + arr[6];
                            label3.Text = "Шифр групи: " + arr[1];
                            mng.SetGroup(arr[1]);
                            label4.Text = "Куратор групи: " + arr[2];
                            label5.Text = "Форма навчання: " + arr[3];
                            label13.Text = "Обрані дисципліни";
                            message = "get_selected_elective_disciplines_table!" + mng.GetLogin();
                            data = Encoding.Unicode.GetBytes(message);
                            MyStream.GetMyStream().Write(data, 0, data.Length);
                            while (!message.Contains("give_selected_elective_disciplines_table!"))
                            {
                                do
                                {
                                    bytes = MyStream.GetMyStream().Read(data, 0, data.Length);
                                    builder.Append(Encoding.Unicode.GetString(data, 0, bytes));
                                }
                                while (MyStream.GetMyStream().DataAvailable);
                                message = builder.ToString();
                                builder.Clear();
                            }
                            arr = message.Split(new char[] { '!' });
                            if (arr[1].Length != 0)
                            {
                                string[] arr1 = arr[1].Split(new char[] { '|' });
                                dataGridView1.Columns.Add("elective_discipline_cipher", "Шифр");
                                dataGridView1.Columns.Add("discipline_name", "Назва");
                                dataGridView1.Columns.Add("lecturer_surname", "Прізвище");
                                dataGridView1.Columns.Add("lecturer_first_name", "Ім'я");
                                dataGridView1.Columns.Add("lecturer_patronymic_name", "По батькові");
                                dataGridView1.Columns.Add("semester", "Семестр");
                                dataGridView1.RowCount = arr1.Length;
                                for (int i = 0; i < arr1.Length; i++)
                                {
                                    string[] arr2 = arr1[i].Split(new char[] { ';' });
                                    for (int j = 0; j < arr2.Length; j++)
                                    {
                                        dataGridView1.Rows[i].Cells[j].Value = arr2[j];
                                    }
                                }
                            }
                            message = "get_all_students_result_table!" + mng.GetName().Split(' ')[0] + ";" + mng.GetName().Split(' ')[1] + ";" + mng.GetName().Split(' ')[2];
                            data = Encoding.Unicode.GetBytes(message);
                            MyStream.GetMyStream().Write(data, 0, data.Length);
                            while (!message.Contains("give_all_students_result_table!"))
                            {
                                do
                                {
                                    bytes = MyStream.GetMyStream().Read(data, 0, data.Length);
                                    builder.Append(Encoding.Unicode.GetString(data, 0, bytes));
                                }
                                while (MyStream.GetMyStream().DataAvailable);
                                message = builder.ToString();
                                builder.Clear();
                            }
                            arr = message.Split(new char[] { '!' });
                            if (arr[1].Length != 0)
                            {
                                string[] arr1 = arr[1].Split(new char[] { '|' });
                                dataGridView15.Columns.Add("discipline_name", "Назва");
                                dataGridView15.Columns.Add("lecturer_surname", "Прізвище");
                                dataGridView15.Columns.Add("lecturer_first_name", "Ім'я");
                                dataGridView15.Columns.Add("lecturer_patronymic_name", "По батькові");
                                dataGridView15.Columns.Add("kind", "Форма оцінювання");
                                dataGridView15.Columns.Add("rating", "Оцінка");
                                dataGridView15.Columns.Add("date", "Дата");
                                dataGridView15.RowCount = arr1.Length;
                                for (int i = 0; i < arr1.Length; i++)
                                {
                                    string[] arr2 = arr1[i].Split(new char[] { ';' });
                                    for (int j = 0; j < arr2.Length; j++)
                                    {
                                        dataGridView15.Rows[i].Cells[j].Value = arr2[j];
                                    }
                                }
                            }
                            label10.Visible = false;
                            label17.Visible = false;
                            label18.Visible = false;
                            label21.Visible = false;
                            label20.Visible = false;
                            label19.Visible = false;
                            label36.Visible = false;
                            label30.Visible = false;
                            comboBox41.Visible = false;
                            comboBox40.Visible = false;
                            comboBox47.Visible = false;
                            comboBox48.Visible = false;
                            comboBox5.Visible = false;
                            comboBox43.Visible = false;
                            comboBox42.Visible = false;
                            comboBox6.Visible = false;
                            button6.Visible = false;
                            button5.Visible = false;
                            button4.Visible = false;
                            button13.Visible = false;
                            button12.Visible = false;
                            button11.Visible = false;

                            dataGridView3.Columns.Add("discipline_cipher", "Шифр");
                            dataGridView3.Columns.Add("discipline_name", "Назва");
                            dataGridView3.Columns.Add("lecturer_surname", "Прізвище");
                            dataGridView3.Columns.Add("lecturer_first_name", "Ім'я");
                            dataGridView3.Columns.Add("lecturer_patronymic_name", "По батькові");
                            dataGridView3.Columns.Add("hours_number", "Кількість годин");
                            dataGridView3.Columns.Add("semester", "Семестр");
                            dataGridView3.Columns.Add("students_number", "Кількість студентів");
                            message = "get_disciplines_chosen_by_student!" + mng.GetName().Split(' ')[0] + ";" + mng.GetName().Split(' ')[1] + ";" + mng.GetName().Split(' ')[2] + "!ФВК!" + mng.GetFacultyName() + "!" + mng.GetGroup();
                            data = Encoding.Unicode.GetBytes(message);
                            MyStream.GetMyStream().Write(data, 0, data.Length);
                            while (!message.Contains("give_disciplines_chosen_by_student!"))
                            {
                                do
                                {
                                    bytes = MyStream.GetMyStream().Read(data, 0, data.Length);
                                    builder.Append(Encoding.Unicode.GetString(data, 0, bytes));
                                }
                                while (MyStream.GetMyStream().DataAvailable);
                                message = builder.ToString();
                                builder.Clear();
                            }
                            arr = message.Split(new char[] { '!' });
                            comboBox3.Items.Clear();
                            comboBox3.Enabled = true;

                            if (arr[1] != "")
                            {
                                string[] arr1 = arr[1].Split(new char[] { '|' });
                                for (int i = 0; i < arr1.Length; i++)
                                {
                                    string[] arr2 = arr1[i].Split(new char[] { ';' });
                                    if (arr2[2] == "ФВК")
                                    {
                                        if (arr2[1] == "1")
                                        {
                                            richTextBox3.Text += "шифр: " + arr2[0] + "; семестр: 1\n";
                                        }
                                        else
                                        {
                                            richTextBox3.Text += "шифр: " + arr2[0] + "; семестр: 2\n";
                                        }
                                    }
                                }
                            }
                            message = "get_FEC_table!" + mng.GetFacultyName() + ";" + mng.GetGroup();
                            data = Encoding.Unicode.GetBytes(message);
                            MyStream.GetMyStream().Write(data, 0, data.Length);
                            while (!message.Contains("give_FEC_table!"))
                            {
                                do
                                {
                                    bytes = MyStream.GetMyStream().Read(data, 0, data.Length);
                                    builder.Append(Encoding.Unicode.GetString(data, 0, bytes));
                                }
                                while (MyStream.GetMyStream().DataAvailable);
                                message = builder.ToString();
                                builder.Clear();
                            }
                            arr = message.Split(new char[] { '!' });
                            if (arr[1].Length != 0)
                            {
                                string[] arr1 = arr[1].Split(new char[] { '|' });
                                dataGridView3.Rows.Clear();
                                dataGridView3.RowCount = arr1.Length;
                                FEC_description = new string[arr1.Length];
                                for (int i = 0; i < arr1.Length; i++)
                                {
                                    string[] arr2 = arr1[i].Split(new char[] { ';' });
                                    for (int j = 0; j < arr2.Length - 1; j++)
                                    {
                                        dataGridView3.Rows[i].Cells[j].Value = arr2[j];
                                    }
                                    FEC_description[i] = arr2[arr2.Length - 1];
                                    if (arr2[6] == "1")
                                    {
                                        FEC_disciplines.Add(new string[] { arr2[0], "1" });
                                    }
                                    else
                                    {
                                        FEC_disciplines.Add(new string[] { arr2[0], "2" });
                                    }
                                }
                            }

                            dataGridView4.Columns.Add("discipline_cipher", "Шифр");
                            dataGridView4.Columns.Add("discipline_name", "Назва");
                            dataGridView4.Columns.Add("lecturer_surname", "Прізвище");
                            dataGridView4.Columns.Add("lecturer_first_name", "Ім'я");
                            dataGridView4.Columns.Add("lecturer_patronymic_name", "По батькові");
                            dataGridView4.Columns.Add("hours_number", "Кількість годин");
                            dataGridView4.Columns.Add("semester", "Семестр");
                            dataGridView4.Columns.Add("students_number", "Кількість студентів");
                            message = "get_disciplines_chosen_by_student!" + mng.GetName().Split(' ')[0] + ";" + mng.GetName().Split(' ')[1] + ";" + mng.GetName().Split(' ')[2] + "!УВК!" + mng.GetFacultyName() + "!" + mng.GetGroup();
                            data = Encoding.Unicode.GetBytes(message);
                            MyStream.GetMyStream().Write(data, 0, data.Length);
                            while (!message.Contains("give_disciplines_chosen_by_student!"))
                            {
                                do
                                {
                                    bytes = MyStream.GetMyStream().Read(data, 0, data.Length);
                                    builder.Append(Encoding.Unicode.GetString(data, 0, bytes));
                                }
                                while (MyStream.GetMyStream().DataAvailable);
                                message = builder.ToString();
                                builder.Clear();
                            }
                            arr = message.Split(new char[] { '!' });
                            comboBox8.Items.Clear();
                            comboBox8.Enabled = true;
                            if (arr[1] != "")
                            {
                                string[] arr1 = arr[1].Split(new char[] { '|' });
                                for (int i = 0; i < arr1.Length; i++)
                                {
                                    string[] arr2 = arr1[i].Split(new char[] { ';' });
                                    if (arr2[2] == "УВК")
                                    {
                                        if (arr2[1] == "1")
                                        {
                                            richTextBox4.Text += "шифр: " + arr2[0] + "; семестр: 1\n";
                                        }
                                        else
                                        {
                                            richTextBox4.Text += "шифр: " + arr2[0] + "; семестр: 2\n";
                                        }
                                    }
                                }
                            }
                            message = "get_UEC_table!" + mng.GetFacultyName() + ";" + mng.GetGroup();
                            data = Encoding.Unicode.GetBytes(message);
                            MyStream.GetMyStream().Write(data, 0, data.Length);
                            while (!message.Contains("give_UEC_table!"))
                            {
                                do
                                {
                                    bytes = MyStream.GetMyStream().Read(data, 0, data.Length);
                                    builder.Append(Encoding.Unicode.GetString(data, 0, bytes));
                                }
                                while (MyStream.GetMyStream().DataAvailable);
                                message = builder.ToString();
                                builder.Clear();
                            }
                            arr = message.Split(new char[] { '!' });
                            if (arr[1].Length != 0)
                            {
                                string[] arr1 = arr[1].Split(new char[] { '|' });
                                dataGridView4.Rows.Clear();
                                dataGridView4.RowCount = arr1.Length;
                                UEC_description = new string[arr1.Length];
                                for (int i = 0; i < arr1.Length; i++)
                                {
                                    string[] arr2 = arr1[i].Split(new char[] { ';' });
                                    for (int j = 0; j < arr2.Length - 1; j++)
                                    {
                                        dataGridView4.Rows[i].Cells[j].Value = arr2[j];
                                    }
                                    UEC_description[i] = arr2[arr2.Length - 1];
                                    if (arr2[6] == "1")
                                    {
                                        UEC_disciplines.Add(new string[] { arr2[0], "1" });
                                    }
                                    else
                                    {
                                        UEC_disciplines.Add(new string[] { arr2[0], "2" });
                                    }
                                }
                            }

                            if (mng.IfElectionsAvailable() != "awaits")
                            {
                                tabPage3.Parent = null;
                            }
                            break;
                        }

                    default:
                        {
                            label13.Location = new Point(718, 186);
                            dataGridView1.Location = new Point(718, 216);
                            label49.Visible = false;
                            dataGridView15.Visible = false;
                            string message = "get_personal_information!" + mng.GetLogin() + ";" + mng.GetPosition();
                            byte[] data = Encoding.Unicode.GetBytes(message);
                            MyStream.GetMyStream().Write(data, 0, data.Length);
                            StringBuilder builder = new StringBuilder();
                            int bytes = 0;
                            while (!message.Contains("give_personal_information!"))
                            {
                                do
                                {
                                    bytes = MyStream.GetMyStream().Read(data, 0, data.Length);
                                    builder.Append(Encoding.Unicode.GetString(data, 0, bytes));
                                }
                                while (MyStream.GetMyStream().DataAvailable);
                                message = builder.ToString();
                                builder.Clear();
                            }
                            string[] arr = message.Split(new char[] { '!' })[1].Split(new char[] { ';' });
                            label1.Text = "ПІБ: " + arr[0];
                            mng.SetName(arr[0]);
                            label2.Text = "Посада: " + mng.GetPosition();
                            label6.Text = "e-mail: " + arr[4];
                            label15.Text = "Телефон: " + arr[5];
                            label16.Text = "Адреса: " + arr[6];
                            label3.Text = "Вчений ступінь: " + arr[1];
                            label4.Text = "Кафедра: " + arr[2];
                            mng.SetLecturerDepartment(arr[2]);
                            label5.Text = "Група, що курирується: " + arr[3];
                            mng.SetGroup(arr[3]);
                            label13.Text = "Дисципліни, що викладаються";

                            dataGridView10.Columns.Add("student_surname", "Прізвище");
                            dataGridView10.Columns.Add("student_first_name", "Ім'я");
                            dataGridView10.Columns.Add("student_patronymic_name", "По батькові");
                            dataGridView10.Columns.Add("general_discipline_name", "Назва");
                            dataGridView10.Columns.Add("points", "Бали");
                            dataGridView10.Columns.Add("result", "Результат");
                            dataGridView10.Columns.Add("assessments_date", "Дата");

                            dataGridView14.Columns.Add("participation_code", "Id");
                            dataGridView14.Columns.Add("student_surname", "Прізвище");
                            dataGridView14.Columns.Add("student_first_name", "Ім'я");
                            dataGridView14.Columns.Add("student_patronymic_name", "По батькові");
                            dataGridView14.Columns.Add("activity_code", "Шифр заходу");
                            dataGridView14.Columns.Add("participation_date", "Дата");

                            dataGridView11.Columns.Add("student_surname", "Прізвище");
                            dataGridView11.Columns.Add("student_first_name", "Ім'я");
                            dataGridView11.Columns.Add("student_patronymic_name", "По батькові");
                            dataGridView11.Columns.Add("general_discipline_name", "Назва");
                            dataGridView11.Columns.Add("points", "Бали");
                            dataGridView11.Columns.Add("exam_date", "Дата");
                            dataGridView11.Columns.Add("rearrangement", "Перескладання");

                            dataGridView12.Columns.Add("student_surname", "Прізвище");
                            dataGridView12.Columns.Add("student_first_name", "Ім'я");
                            dataGridView12.Columns.Add("student_patronymic_name", "По батькові");
                            dataGridView12.Columns.Add("general_discipline_name", "Назва");
                            dataGridView12.Columns.Add("points", "Бали");
                            dataGridView12.Columns.Add("rearrangement_exam_date", "Дата");

                            dataGridView13.Columns.Add("student_surname", "Прізвище");
                            dataGridView13.Columns.Add("student_first_name", "Ім'я");
                            dataGridView13.Columns.Add("student_patronymic_name", "По батькові");
                            dataGridView13.Columns.Add("elective_discipline_cipher", "Шифр");
                            dataGridView13.Columns.Add("points", "Бали");
                            dataGridView13.Columns.Add("result", "Результат");
                            dataGridView13.Columns.Add("assessments_date", "Дата");

                            dataGridView9.Columns.Add("student_surname", "Прізвище");
                            dataGridView9.Columns.Add("student_first_name", "Ім'я");
                            dataGridView9.Columns.Add("student_patronymic_name", "По батькові");
                            dataGridView9.Columns.Add("final_points", "Рейтингові бали");

                            message = "get_selected_disciplines_names!" + mng.GetLogin();
                            data = Encoding.Unicode.GetBytes(message);
                            MyStream.GetMyStream().Write(data, 0, data.Length);
                            while (!message.Contains("give_selected_disciplines_names!"))
                            {
                                do
                                {
                                    bytes = MyStream.GetMyStream().Read(data, 0, data.Length);
                                    builder.Append(Encoding.Unicode.GetString(data, 0, bytes));
                                }
                                while (MyStream.GetMyStream().DataAvailable);
                                message = builder.ToString();
                                builder.Clear();
                            }
                            arr = message.Split(new char[] { '!' });
                            if (arr[1].Length != 0)
                            {
                                string[] arr1 = arr[1].Split(new char[] { '|' });
                                string[] disciplines_names = new string[arr1.Length];
                                for (int i = 0; i < arr1.Length; i++)
                                {
                                    string[] arr2 = arr1[i].Split(new char[] { ';' });
                                    disciplines_names[i] = arr2[0];
                                }
                                if (position == "викладач")
                                    comboBox32.Items.AddRange(disciplines_names);
                                comboBox39.Items.AddRange(disciplines_names);
                            }

                            mng.SetFacultyName();
                            //mng.GetDepartmentsNames(mng.GetFacultyName());

                            message = "get_teach_general_disciplines_table!" + mng.GetName();
                            data = Encoding.Unicode.GetBytes(message);
                            MyStream.GetMyStream().Write(data, 0, data.Length);
                            while (!message.Contains("give_teach_general_disciplines_table!"))
                            {
                                do
                                {
                                    bytes = MyStream.GetMyStream().Read(data, 0, data.Length);
                                    builder.Append(Encoding.Unicode.GetString(data, 0, bytes));
                                }
                                while (MyStream.GetMyStream().DataAvailable);
                                message = builder.ToString();
                                builder.Clear();
                            }
                            arr = message.Split(new char[] { '!' });
                            if (arr[1].Length != 0)
                            {
                                string[] arr1 = arr[1].Split(new char[] { '|' });
                                dataGridView1.Columns.Add("discipline_name", "Назва");
                                dataGridView1.Columns.Add("hours_number", "Кількість годин");
                                dataGridView1.Columns.Add("semester", "Семестр");
                                dataGridView1.Columns.Add("evaluation_form", "Форма оцінювання");
                                dataGridView1.RowCount = arr1.Length;
                                List<string> exams = new List<string>();
                                List<string> assessments = new List<string>();
                                for (int i = 0; i < arr1.Length; i++)
                                {
                                    string[] arr2 = arr1[i].Split(new char[] { ';' });
                                    for (int j = 0; j < arr2.Length; j++)
                                    {
                                        if (j == 3 && arr2[3] == "диф. залік*")
                                        {
                                            arr2[j] = arr2[j].Remove(arr2[j].Length - 1);
                                        }
                                        dataGridView1.Rows[i].Cells[j].Value = arr2[j];
                                    }
                                    if (arr2[3] == "екзамен")
                                    {
                                        exams.Add(arr2[0]);
                                    }
                                    else if (arr2[3] == "диф. залік")
                                    {
                                        assessments.Add(arr2[0]);
                                    }
                                }
                                comboBox31.Items.AddRange(exams.ToArray());
                                comboBox24.Items.AddRange(assessments.ToArray());
                            }

                            message = "get_university_activities!";
                            data = Encoding.Unicode.GetBytes(message);
                            MyStream.GetMyStream().Write(data, 0, data.Length);
                            while (!message.Contains("give_university_activities!"))
                            {
                                do
                                {
                                    bytes = MyStream.GetMyStream().Read(data, 0, data.Length);
                                    builder.Append(Encoding.Unicode.GetString(data, 0, bytes));
                                }
                                while (MyStream.GetMyStream().DataAvailable);
                                message = builder.ToString();
                                builder.Clear();
                            }
                            arr = message.Split(new char[] { '!' });
                            if (arr[1].Length != 0)
                            {
                                comboBox56.Items.AddRange(arr[1].Split('|'));
                            }

                            //dataGridView2.Columns.Add("student_surname", "Прізвище");
                            //dataGridView2.Columns.Add("student_first_name", "Ім'я");
                            //dataGridView2.Columns.Add("student_patronymic_name", "По батькові");
                            //dataGridView2.Columns.Add("education_form", "Форма навчання");
                            //dataGridView2.Columns.Add("student_street", "Вулиця");
                            //dataGridView2.Columns.Add("student_house", "Дім");
                            //dataGridView2.Columns.Add("student_city", "Місто");
                            //dataGridView2.Columns.Add("student_country", "Країна");
                            //dataGridView2.Columns.Add("student_phone", "Телефон");
                            //dataGridView2.Columns.Add("student_email", "e-mail");

                            dataGridView3.Columns.Add("discipline_cipher", "Шифр");
                            dataGridView3.Columns.Add("discipline_name", "Назва");
                            dataGridView3.Columns.Add("lecturer_surname", "Прізвище");
                            dataGridView3.Columns.Add("lecturer_first_name", "Ім'я");
                            dataGridView3.Columns.Add("lecturer_patronymic_name", "По батькові");
                            dataGridView3.Columns.Add("hours_number", "Кількість годин");
                            dataGridView3.Columns.Add("semester", "Семестр");
                            dataGridView3.Columns.Add("students_number", "Кількість студентів");

                            dataGridView4.Columns.Add("discipline_cipher", "Шифр");
                            dataGridView4.Columns.Add("discipline_name", "Назва");
                            dataGridView4.Columns.Add("lecturer_surname", "Прізвище");
                            dataGridView4.Columns.Add("lecturer_first_name", "Ім'я");
                            dataGridView4.Columns.Add("lecturer_patronymic_name", "По батькові");
                            dataGridView4.Columns.Add("hours_number", "Кількість годин");
                            dataGridView4.Columns.Add("semester", "Семестр");
                            dataGridView4.Columns.Add("students_number", "Кількість студентів");

                            if (mng.IfElectionsAvailable() == "awaits" || comboBox39.Items.Count != 0)
                            {
                                tabPage15.Parent = null;
                            }

                            switch (position)
                            {
                                case "викладач":
                                    {
                                        tabPage17.Parent = null;
                                        radioButton42.Visible = false;
                                        comboBox33.Visible = false;
                                        comboBox4.Visible = false;
                                        if (mng.GetGroup() != "-")
                                        {
                                            label18.Location = new Point(6, 415);
                                            comboBox5.Location = new Point(6, 445);
                                            label19.Location = new Point(6, 415);
                                            comboBox6.Location = new Point(6, 445);
                                            dataGridView2.Location = new Point(6, 15);
                                            dataGridView2.Size = new Size(796, 593);
                                            comboBox1.Visible = false;
                                            comboBox2.Visible = false;
                                            comboBox34.Visible = false;

                                            //UpdateTeachersJournalTable(mng.GetGroup());

                                            label10.Visible = false;
                                            label17.Visible = false;
                                            label21.Visible = false;
                                            label20.Visible = false;
                                            label36.Visible = false;
                                            label30.Visible = false;
                                            label44.Visible = false;
                                            label40.Visible = false;
                                            label43.Visible = false;
                                            comboBox41.Visible = false;
                                            comboBox47.Visible = false;
                                            comboBox40.Visible = false;
                                            comboBox43.Visible = false;
                                            comboBox48.Visible = false;
                                            comboBox42.Visible = false;
                                            comboBox54.Visible = false;
                                            comboBox55.Visible = false;
                                            comboBox52.Visible = false;
                                            button6.Visible = false;
                                            button5.Visible = false;
                                            button4.Visible = false;
                                            button13.Visible = false;
                                            button12.Visible = false;
                                            button11.Visible = false;

                                            arr = mng.GetStudentsNames(mng.GetGroup());

                                            comboBox9.Items.AddRange(arr);
                                            if (comboBox9.Items.Count != 0)
                                                comboBox9.SelectedIndex = 0;

                                            comboBox5.Items.AddRange(arr);
                                            if (comboBox5.Items.Count != 0 && (string)comboBox5.Items[0] != "")
                                                comboBox5.SelectedIndex = 0;

                                            comboBox6.Items.AddRange(arr);
                                            if (comboBox6.Items.Count != 0 && (string)comboBox6.Items[0] != "")
                                                comboBox6.SelectedIndex = 0;

                                            comboBox53.Items.AddRange(arr);
                                            if (comboBox53.Items.Count != 0 && (string)comboBox53.Items[0] != "")
                                                comboBox53.SelectedIndex = 0;
                                        }
                                        else
                                        {

                                            tabPage2.Parent = null;
                                            tabPage3.Parent = null;
                                            tabPage16.Parent = null;
                                        }
                                        break;
                                    }

                                default:
                                    {

                                        switch (position)
                                        {
                                            case "член НМРФ":
                                                {
                                                    tabPage17.Parent = null;
                                                    break;
                                                }

                                            default:
                                                {
                                                    break;
                                                }
                                        }
                                        break;
                                    }
                            }
                            break;
                        }
                }

                // запускаем новый поток для получения данных
                Thread receiveThread = new Thread(new ThreadStart(ReceiveMessage));
                receiveThread.Start(); //старт потока
                comboBox37.SelectedIndex = 0;
                comboBox44.SelectedIndex = 0;
                comboBox11.SelectedIndex = 0;
                comboBox22.SelectedIndex = 0;
                comboBox13.SelectedIndex = 0;
                comboBox14.SelectedIndex = 0;
                if (tabPage9.Parent != null)
                    comboBox23.SelectedIndex = 0;
                if (tabPage10.Parent != null)
                    comboBox46.SelectedIndex = 0;
                if (comboBox32.Items.Count != 0)
                    comboBox32.SelectedIndex = 0;
                if (tabPage15.Parent != null && tabPage12.Parent != null)
                {
                    comboBox39.SelectedIndex = 0;
                }
                if (comboBox31.Items.Count != 0)
                {
                    comboBox31.SelectedIndex = 0;
                    comboBox30.SelectedIndex = 0;
                }
                else
                {
                    tabPage14.Parent = null;
                }
                if (comboBox24.Items.Count != 0)
                {
                    comboBox24.SelectedIndex = 0;
                    comboBox25.SelectedIndex = 0;
                }
                else
                {
                    tabPage13.Parent = null;
                }
                if (tabPage16.Parent != null && tabPage12.Parent != null && comboBox56.Items.Count != 0)
                {
                    comboBox56.SelectedIndex = 0;
                    if (comboBox55.Visible == true)
                        comboBox55.SelectedIndex = 0;
                }
                if (tabPage12.Parent != null)
                    comboBox20.SelectedIndex = 0;
                if (tabPage2.Parent != null)
                {
                    comboBox1.SelectedIndex = 0;
                    comboBox33.SelectedIndex = 0;
                    comboBox4.SelectedIndex = 0;
                }
                if (tabPage3.Parent != null && mng.GetPosition() != "студент" )
                {
                    comboBox41.SelectedIndex = 0;
                    comboBox43.SelectedIndex = 0;
                }
                if (tabPage3.Parent != null)
                {
                    if (comboBox57.Items.Count != 0)
                        comboBox57.SelectedIndex = 0;
                    if (comboBox58.Items.Count != 0)
                        comboBox58.SelectedIndex = 0;
                }
                if (tabPage17.Parent != null)
                {
                    comboBox69.SelectedItem = 0;
                    comboBox71.SelectedItem = 0;
                    comboBox74.SelectedItem = 0;
                    comboBox76.SelectedItem = 0;
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        void ReceiveMessage()
        {
            while (true)
            {
                try
                {
                    byte[] data = new byte[64]; // буфер для получаемых данных
                    StringBuilder builder = new StringBuilder();
                    int bytes = 0;
                    do
                    {
                        bytes = MyStream.GetMyStream().Read(data, 0, data.Length);
                        builder.Append(Encoding.Unicode.GetString(data, 0, bytes));
                    }
                    while (MyStream.GetMyStream().DataAvailable);

                    string message = builder.ToString();
                    string[] arr = message.Split(new char[] { '!' });
                    Action action = () =>
                    {
                        if (message == "pause")
                        {
                            button1.Enabled = false;
                            button3.Enabled = false;
                            button5.Enabled = false;
                            button6.Enabled = false;
                            button7.Enabled = false;
                            button9.Enabled = false;
                            Thread myThread = new Thread(() => MessageBox.Show("Відбувається зміна бази даних!"));
                            myThread.Start();
                        }
                        else if (message == "continue")
                        {
                            button1.Enabled = true;
                            button3.Enabled = true;
                            button5.Enabled = true;
                            button6.Enabled = true;
                            button7.Enabled = true;
                            button9.Enabled = true;
                        }
                        else
                        {
                            switch (arr[0])
                            {
                                case "give_sorted_students":
                                    {
                                        switch (arr[2])
                                        {
                                            case "comboBox2":
                                                {
                                                    dataGridView2.Rows.Clear();
                                                    dataGridView2.Columns.Clear();
                                                    if (arr[1].Length != 0)
                                                    {
                                                        string[] arr1 = arr[1].Split(new char[] { '|' });
                                                        string[] arr2 = arr1[0].Split(new char[] { ';' });
                                                        dataGridView2.Columns.Add("student_surname", "Прізвище");
                                                        dataGridView2.Columns.Add("student_first_name", "Ім'я");
                                                        dataGridView2.Columns.Add("student_patronymic_name", "По батькові");
                                                        dataGridView2.Columns.Add("group_cipher", "Шифр групи");
                                                        dataGridView2.Columns.Add("education_form", "Форма навчання");
                                                        dataGridView2.Columns.Add("student_street", "Вулиця");
                                                        dataGridView2.Columns.Add("student_house", "Дім");
                                                        dataGridView2.Columns.Add("student_city", "Місто");
                                                        dataGridView2.Columns.Add("student_country", "Країна");
                                                        dataGridView2.Columns.Add("student_current_street", "Поточна вулиця");
                                                        dataGridView2.Columns.Add("student_current_house", "Поточний дім");
                                                        dataGridView2.Columns.Add("student_current_city", "Поточне місто");
                                                        dataGridView2.Columns.Add("student_current_country", "Поточна країна");
                                                        dataGridView2.Columns.Add("student_phone", "Телефон");
                                                        dataGridView2.Columns.Add("student_email", "E-mail");
                                                        dataGridView2.Columns.Add("student_login", "Логін");
                                                        dataGridView2.RowCount = arr1.Length;
                                                        for (int i = 0; i < arr1.Length; i++)
                                                        {
                                                            arr2 = arr1[i].Split(new char[] { ';' });
                                                            for (int j = 0; j < arr2.Length; j++)
                                                            {
                                                                dataGridView2.Rows[i].Cells[j].Value = arr2[j];
                                                            }
                                                        }
                                                    }
                                                    break;
                                                }
                                            case "comboBox16":
                                                {
                                                    dataGridView7.Rows.Clear();
                                                    dataGridView7.Columns.Clear();
                                                    if (arr[1].Length != 0)
                                                    {
                                                        string[] arr1 = arr[1].Split(new char[] { '|' });
                                                        string[] arr2 = arr1[0].Split(new char[] { ';' });
                                                        dataGridView7.Columns.Add("student_surname", "Прізвище");
                                                        dataGridView7.Columns.Add("student_first_name", "Ім'я");
                                                        dataGridView7.Columns.Add("student_patronymic_name", "По батькові");
                                                        dataGridView7.Columns.Add("group_cipher", "Шифр групи");
                                                        dataGridView7.Columns.Add("education_form", "Форма навчання");
                                                        dataGridView7.Columns.Add("student_street", "Вулиця");
                                                        dataGridView7.Columns.Add("student_house", "Дім");
                                                        dataGridView7.Columns.Add("student_city", "Місто");
                                                        dataGridView7.Columns.Add("student_country", "Країна");
                                                        dataGridView7.Columns.Add("student_current_street", "Поточна вулиця");
                                                        dataGridView7.Columns.Add("student_current_house", "Поточний дім");
                                                        dataGridView7.Columns.Add("student_current_city", "Поточне місто");
                                                        dataGridView7.Columns.Add("student_current_country", "Поточна країна");
                                                        dataGridView7.Columns.Add("student_phone", "Телефон");
                                                        dataGridView7.Columns.Add("student_email", "E-mail");
                                                        dataGridView7.Columns.Add("student_login", "Логін");
                                                        dataGridView7.RowCount = arr1.Length;
                                                        for (int i = 0; i < arr1.Length; i++)
                                                        {
                                                            arr2 = arr1[i].Split(new char[] { ';' });
                                                            for (int j = 0; j < arr2.Length; j++)
                                                            {
                                                                dataGridView7.Rows[i].Cells[j].Value = arr2[j];
                                                            }
                                                        }
                                                    }
                                                    break;
                                                }
                                        }
                                        break;
                                    }
                                case "give_grouped_students":
                                    {
                                        dataGridView2.Rows.Clear();
                                        dataGridView2.Columns.Clear();
                                        if (arr[1].Length != 0)
                                        {
                                            string[] arr1 = arr[1].Split(new char[] { '|' });
                                            string[] arr2 = arr1[0].Split(new char[] { ';' });
                                            dataGridView2.Columns.Add("education_form", "Форма навчання");
                                            dataGridView2.Columns.Add("student_count", "Кількість студентів");
                                            dataGridView2.RowCount = arr1.Length;
                                            for (int i = 0; i < arr1.Length; i++)
                                            {
                                                arr2 = arr1[i].Split(new char[] { ';' });
                                                for (int j = 0; j < arr2.Length; j++)
                                                {
                                                    dataGridView2.Rows[i].Cells[j].Value = arr2[j];
                                                }
                                            }
                                        }
                                        break;
                                    }
                                case "give_foreign_students":
                                    {
                                        switch (arr[2])
                                        {
                                            case "comboBox2":
                                                {
                                                    dataGridView2.Rows.Clear();
                                                    dataGridView2.Columns.Clear();
                                                    if (arr[1].Length != 0)
                                                    {
                                                        string[] arr1 = arr[1].Split(new char[] { '|' });
                                                        string[] arr2 = arr1[0].Split(new char[] { ';' });
                                                        dataGridView2.Columns.Add("student_surname", "Прізвище");
                                                        dataGridView2.Columns.Add("student_first_name", "Ім'я");
                                                        dataGridView2.Columns.Add("student_patronymic_name", "По батькові");
                                                        dataGridView2.Columns.Add("group_cipher", "Шифр групи");
                                                        dataGridView2.Columns.Add("education_form", "Форма навчання");
                                                        dataGridView2.Columns.Add("student_street", "Вулиця");
                                                        dataGridView2.Columns.Add("student_house", "Дім");
                                                        dataGridView2.Columns.Add("student_city", "Місто");
                                                        dataGridView2.Columns.Add("student_country", "Країна");
                                                        dataGridView2.Columns.Add("student_current_street", "Поточна вулиця");
                                                        dataGridView2.Columns.Add("student_current_house", "Поточний дім");
                                                        dataGridView2.Columns.Add("student_current_city", "Поточне місто");
                                                        dataGridView2.Columns.Add("student_current_country", "Поточна країна");
                                                        dataGridView2.Columns.Add("student_phone", "Телефон");
                                                        dataGridView2.Columns.Add("student_email", "E-mail");
                                                        dataGridView2.Columns.Add("student_login", "Логін");
                                                        dataGridView2.RowCount = arr1.Length;
                                                        for (int i = 0; i < arr1.Length; i++)
                                                        {
                                                            arr2 = arr1[i].Split(new char[] { ';' });
                                                            for (int j = 0; j < arr2.Length; j++)
                                                            {
                                                                dataGridView2.Rows[i].Cells[j].Value = arr2[j];
                                                            }
                                                        }
                                                    }
                                                    break;
                                                }
                                            case "comboBox16":
                                                {
                                                    dataGridView7.Rows.Clear();
                                                    dataGridView7.Columns.Clear();
                                                    if (arr[1].Length != 0)
                                                    {
                                                        string[] arr1 = arr[1].Split(new char[] { '|' });
                                                        string[] arr2 = arr1[0].Split(new char[] { ';' });
                                                        dataGridView7.Columns.Add("student_surname", "Прізвище");
                                                        dataGridView7.Columns.Add("student_first_name", "Ім'я");
                                                        dataGridView7.Columns.Add("student_patronymic_name", "По батькові");
                                                        dataGridView7.Columns.Add("group_cipher", "Шифр групи");
                                                        dataGridView7.Columns.Add("education_form", "Форма навчання");
                                                        dataGridView7.Columns.Add("student_street", "Вулиця");
                                                        dataGridView7.Columns.Add("student_house", "Дім");
                                                        dataGridView7.Columns.Add("student_city", "Місто");
                                                        dataGridView7.Columns.Add("student_country", "Країна");
                                                        dataGridView7.Columns.Add("student_current_street", "Поточна вулиця");
                                                        dataGridView7.Columns.Add("student_current_house", "Поточний дім");
                                                        dataGridView7.Columns.Add("student_current_city", "Поточне місто");
                                                        dataGridView7.Columns.Add("student_current_country", "Поточна країна");
                                                        dataGridView7.Columns.Add("student_phone", "Телефон");
                                                        dataGridView7.Columns.Add("student_email", "E-mail");
                                                        dataGridView7.Columns.Add("student_login", "Логін");
                                                        dataGridView7.RowCount = arr1.Length;
                                                        for (int i = 0; i < arr1.Length; i++)
                                                        {
                                                            arr2 = arr1[i].Split(new char[] { ';' });
                                                            for (int j = 0; j < arr2.Length; j++)
                                                            {
                                                                dataGridView7.Rows[i].Cells[j].Value = arr2[j];
                                                            }
                                                        }
                                                    }
                                                    break;
                                                }
                                        }
                                        break;
                                    }
                                case "give_active_students":
                                    {
                                        dataGridView2.Rows.Clear();
                                        dataGridView2.Columns.Clear();
                                        if (arr[1].Length != 0)
                                        {
                                            string[] arr1 = arr[1].Split(new char[] { '|' });
                                            string[] arr2 = arr1[0].Split(new char[] { ';' });
                                            dataGridView2.Columns.Add("student_surname", "Прізвище");
                                            dataGridView2.Columns.Add("student_first_name", "Ім'я");
                                            dataGridView2.Columns.Add("student_patronymic_name", "По батькові");
                                            dataGridView2.RowCount = arr1.Length;
                                            for (int i = 0; i < arr1.Length; i++)
                                            {
                                                arr2 = arr1[i].Split(new char[] { ';' });
                                                for (int j = 0; j < arr2.Length; j++)
                                                {
                                                    dataGridView2.Rows[i].Cells[j].Value = arr2[j];
                                                }
                                            }
                                        }
                                        break;
                                    }
                                case "give_student_selected_disciplines":
                                    {
                                        dataGridView2.Rows.Clear();
                                        dataGridView2.Columns.Clear();
                                        if (arr[1].Length != 0)
                                        {
                                            string[] arr1 = arr[1].Split(new char[] { '|' });
                                            string[] arr2 = arr1[0].Split(new char[] { ';' });
                                            dataGridView2.Columns.Add("discipline_name", "Назва дисципліни");
                                            dataGridView2.RowCount = arr1.Length;
                                            for (int i = 0; i < arr1.Length; i++)
                                            {
                                                arr2 = arr1[i].Split(new char[] { ';' });
                                                for (int j = 0; j < arr2.Length; j++)
                                                {
                                                    dataGridView2.Rows[i].Cells[j].Value = arr2[j];
                                                }
                                            }
                                        }
                                        break;
                                    }
                                case "give_semester_department_selected_disciplines":
                                    {
                                        dataGridView2.Rows.Clear();
                                        dataGridView2.Columns.Clear();
                                        if (arr[1].Length != 0)
                                        {
                                            string[] arr1 = arr[1].Split(new char[] { '|' });
                                            string[] arr2 = arr1[0].Split(new char[] { ';' });
                                            dataGridView2.Columns.Add("discipline_name", "Назва дисципліни");
                                            dataGridView2.RowCount = arr1.Length;
                                            for (int i = 0; i < arr1.Length; i++)
                                            {
                                                arr2 = arr1[i].Split(new char[] { ';' });
                                                for (int j = 0; j < arr2.Length; j++)
                                                {
                                                    dataGridView2.Rows[i].Cells[j].Value = arr2[j];
                                                }
                                            }
                                        }
                                        break;
                                    }
                                case "give_students_chosen_selected_discipline":
                                    {
                                        dataGridView2.Rows.Clear();
                                        dataGridView2.Columns.Clear();
                                        if (arr[1].Length != 0)
                                        {
                                            string[] arr1 = arr[1].Split(new char[] { '|' });
                                            string[] arr2 = arr1[0].Split(new char[] { ';' });
                                            dataGridView2.Columns.Add("student_surname", "Прізвище");
                                            dataGridView2.Columns.Add("student_first_name", "Ім'я");
                                            dataGridView2.Columns.Add("student_patronymic_name", "По батькові");
                                            dataGridView2.Columns.Add("group_cipher", "Шифр групи");
                                            dataGridView2.Columns.Add("education_form", "Форма навчання");
                                            dataGridView2.Columns.Add("student_street", "Вулиця");
                                            dataGridView2.Columns.Add("student_house", "Дім");
                                            dataGridView2.Columns.Add("student_city", "Місто");
                                            dataGridView2.Columns.Add("student_country", "Країна");
                                            dataGridView2.Columns.Add("student_current_street", "Поточна вулиця");
                                            dataGridView2.Columns.Add("student_current_house", "Поточний дім");
                                            dataGridView2.Columns.Add("student_current_city", "Поточне місто");
                                            dataGridView2.Columns.Add("student_current_country", "Поточна країна");
                                            dataGridView2.Columns.Add("student_phone", "Телефон");
                                            dataGridView2.Columns.Add("student_email", "E-mail");
                                            dataGridView2.Columns.Add("student_login", "Логін");
                                            dataGridView2.RowCount = arr1.Length;
                                            for (int i = 0; i < arr1.Length; i++)
                                            {
                                                arr2 = arr1[i].Split(new char[] { ';' });
                                                for (int j = 0; j < arr2.Length; j++)
                                                {
                                                    dataGridView2.Rows[i].Cells[j].Value = arr2[j];
                                                }
                                            }
                                        }
                                        break;
                                    }
                                /*case "give_teachers_journal_table":
                                    {
                                        comboBox9.Items.Clear();
                                        string[] arr1 = arr;
                                        if (arr1.Length != 1)
                                        {
                                            string[] arr2 = arr1[1].Split(new char[] { '|' });
                                            dataGridView2.Rows.Clear();
                                            dataGridView2.RowCount = arr2.Length;
                                            string[] students = new string[arr2.Length];
                                            for (int i = 0; i < arr2.Length; i++)
                                            {
                                                string[] arr3 = arr2[i].Split(new char[] { ';' });
                                                for (int j = 0; j < arr3.Length; j++)
                                                {
                                                    dataGridView2.Rows[i].Cells[j].Value = arr3[j];
                                                }
                                                students[i] = arr3[0] + " " + arr3[1] + " " + arr3[2];
                                            }
                                            comboBox9.Items.AddRange(students);
                                            if (comboBox9.Items.Count != 0)
                                                comboBox9.SelectedIndex = 0;
                                        }
                                        break;
                                    }*/
                                case "give_disciplines_chosen_by_student":
                                    {
                                        if (arr[2] == "ФВК")
                                        {
                                            richTextBox3.Text = "";
                                            if (arr[1] != "|")
                                            {
                                                string[] arr1 = arr[1].Split(new char[] { '|' });
                                                for (int i = 0; i < arr1.Length; i++)
                                                {
                                                    string[] arr2 = arr1[i].Split(new char[] { ';' });
                                                    if (arr2[2] == "ФВК")
                                                    {
                                                        if (arr2[1] == "1")
                                                        {
                                                            richTextBox3.Text += "шифр: " + arr2[0] + "; семестр: 1\n";
                                                        }
                                                        else
                                                        {
                                                            richTextBox3.Text += "шифр: " + arr2[0] + "; семестр: 2\n";
                                                        }
                                                    }
                                                }
                                            }
                                            richTextBox3.Text += "Залишилось ще " + arr[5] + " ФВК дисциплін";
                                            message = "get_FEC_table!" + arr[3] + ";" + arr[4];
                                            data = Encoding.Unicode.GetBytes(message);
                                            MyStream.GetMyStream().Write(data, 0, data.Length);
                                        }
                                        else
                                        {
                                            richTextBox4.Text = "";
                                            if (arr[1] != "|")
                                            {
                                                string[] arr1 = arr[1].Split(new char[] { '|' });
                                                for (int i = 0; i < arr1.Length; i++)
                                                {
                                                    string[] arr2 = arr1[i].Split(new char[] { ';' });
                                                    if (arr2[2] == "УВК")
                                                    {
                                                        if (arr2[1] == "1")
                                                        {
                                                            richTextBox4.Text += "шифр: " + arr2[0] + "; семестр: 1\n";
                                                        }
                                                        else
                                                        {
                                                            richTextBox4.Text += "шифр: " + arr2[0] + "; семестр: 2\n";
                                                        }
                                                    }
                                                }
                                            }
                                            richTextBox4.Text += "Залишилось ще " + arr[6] + " УВК дисциплін";
                                            message = "get_UEC_table!" + arr[3] + ";" + arr[4];
                                            data = Encoding.Unicode.GetBytes(message);
                                            MyStream.GetMyStream().Write(data, 0, data.Length);
                                        }
                                        
                                        break;
                                    }
                                case "give_FEC_table":
                                    {
                                        FEC_disciplines = new List<string[]>();
                                        if (arr[1].Length != 0)
                                        {
                                            string[] arr1 = arr[1].Split(new char[] { '|' });
                                            dataGridView3.Rows.Clear();
                                            dataGridView3.RowCount = arr1.Length;
                                            FEC_description = new string[arr1.Length];
                                            for (int i = 0; i < arr1.Length; i++)
                                            {
                                                string[] arr2 = arr1[i].Split(new char[] { ';' });
                                                for (int j = 0; j < arr2.Length - 1; j++)
                                                {
                                                    dataGridView3.Rows[i].Cells[j].Value = arr2[j];
                                                }
                                                FEC_description[i] = arr2[arr2.Length - 1];
                                                if (arr2[6] == "1")
                                                {
                                                    FEC_disciplines.Add(new string[] { arr2[0], "1" });
                                                }
                                                else
                                                {
                                                    FEC_disciplines.Add(new string[] { arr2[0], "2" });
                                                }
                                            }
                                        }
                                        comboBox57.SelectedIndex = 1;
                                        comboBox57.SelectedIndex = 0;
                                        break;
                                    }
                                case "give_UEC_table":
                                    {
                                        UEC_disciplines = new List<string[]>();
                                        if (arr[1].Length != 0)
                                        {
                                            string[] arr1 = arr[1].Split(new char[] { '|' });
                                            dataGridView4.Rows.Clear();
                                            dataGridView4.RowCount = arr1.Length;
                                            UEC_description = new string[arr1.Length];
                                            for (int i = 0; i < arr1.Length; i++)
                                            {
                                                string[] arr2 = arr1[i].Split(new char[] { ';' });
                                                for (int j = 0; j < arr2.Length - 1; j++)
                                                {
                                                    dataGridView4.Rows[i].Cells[j].Value = arr2[j];
                                                }
                                                UEC_description[i] = arr2[arr2.Length - 1];
                                                if (arr2[6] == "1")
                                                {
                                                    UEC_disciplines.Add(new string[] { arr2[0], "1" });
                                                }
                                                else
                                                {
                                                    UEC_disciplines.Add(new string[] { arr2[0], "2" });
                                                }
                                            }
                                        }
                                        comboBox58.SelectedIndex = 1;
                                        comboBox58.SelectedIndex = 0;
                                        break;
                                    }
                                case "give_general_assessments_results_table":
                                    {
                                        if (arr[1].Length != 0)
                                        {
                                            string[] arr1 = arr[1].Split(new char[] { '|' });
                                            dataGridView10.Rows.Clear();
                                            dataGridView10.RowCount = arr1.Length;
                                            for (int i = 0; i < arr1.Length; i++)
                                            {
                                                string[] arr2 = arr1[i].Split(new char[] { ';' });
                                                for (int j = 0; j < arr2.Length; j++)
                                                {
                                                    dataGridView10.Rows[i].Cells[j].Value = arr2[j];
                                                }
                                            }
                                        }
                                        break;
                                    }
                                case "give_student_activities_table":
                                    {
                                        if (arr[1].Length != 0)
                                        {
                                            string[] arr1 = arr[1].Split(new char[] { '|' });
                                            dataGridView14.Rows.Clear();
                                            dataGridView14.RowCount = arr1.Length;
                                            for (int i = 0; i < arr1.Length; i++)
                                            {
                                                string[] arr2 = arr1[i].Split(new char[] { ';' });
                                                for (int j = 0; j < arr2.Length; j++)
                                                {
                                                    dataGridView14.Rows[i].Cells[j].Value = arr2[j];
                                                }
                                            }
                                        }
                                        break;
                                    }
                                case "give_exam_results_table":
                                    {
                                        if (arr[1].Length != 0)
                                        {
                                            string[] arr1 = arr[1].Split(new char[] { '|' });
                                            dataGridView11.Rows.Clear();
                                            dataGridView11.RowCount = arr1.Length;
                                            for (int i = 0; i < arr1.Length; i++)
                                            {
                                                string[] arr2 = arr1[i].Split(new char[] { ';' });
                                                for (int j = 0; j < arr2.Length; j++)
                                                {
                                                    dataGridView11.Rows[i].Cells[j].Value = arr2[j];
                                                }
                                            }
                                        }
                                        message = "get_exam_rearrangement_table!" + comboBox31.Text;
                                        data = Encoding.Unicode.GetBytes(message);
                                        MyStream.GetMyStream().Write(data, 0, data.Length);
                                        break;
                                    }
                                case "give_exam_rearrangement_table":
                                    {
                                        if (arr[1].Length != 0)
                                        {
                                            string[] arr1 = arr[1].Split(new char[] { '|' });
                                            dataGridView12.Rows.Clear();
                                            dataGridView12.RowCount = arr1.Length;
                                            for (int i = 0; i < arr1.Length; i++)
                                            {
                                                string[] arr2 = arr1[i].Split(new char[] { ';' });
                                                for (int j = 0; j < arr2.Length; j++)
                                                {
                                                    dataGridView12.Rows[i].Cells[j].Value = arr2[j];
                                                }
                                            }
                                        }
                                        break;
                                    }
                                case "give_elective_assessments_results_table":
                                    {
                                        if (arr[1].Length != 0)
                                        {
                                            string[] arr1 = arr[1].Split(new char[] { '|' });
                                            dataGridView13.Rows.Clear();
                                            dataGridView13.RowCount = arr1.Length;
                                            for (int i = 0; i < arr1.Length; i++)
                                            {
                                                string[] arr2 = arr1[i].Split(new char[] { ';' });
                                                for (int j = 0; j < arr2.Length; j++)
                                                {
                                                    dataGridView13.Rows[i].Cells[j].Value = arr2[j];
                                                }
                                            }
                                        }
                                        break;
                                    }
                                case "give_departments_names":
                                    {
                                        switch (arr[2])
                                        {
                                            case "comboBox1":
                                                {
                                                    comboBox34.Items.Clear();
                                                    comboBox34.Items.AddRange(arr[1].Split(new char[] { '|' }));
                                                    if (comboBox34.Items.Count != 0)
                                                        comboBox34.SelectedIndex = 0;
                                                    break;
                                                }
                                            case "comboBox41":
                                                {
                                                    comboBox47.Items.Clear();
                                                    comboBox47.Items.AddRange(arr[1].Split(new char[] { '|' }));
                                                    if (comboBox47.Items.Count != 0)
                                                        comboBox47.SelectedIndex = 0;
                                                    break;
                                                }
                                            case "comboBox43":
                                                {
                                                    comboBox48.Items.Clear();
                                                    comboBox48.Items.AddRange(arr[1].Split(new char[] { '|' }));
                                                    if (comboBox48.Items.Count != 0)
                                                        comboBox48.SelectedIndex = 0;
                                                    break;
                                                }
                                            case "comboBox25":
                                                {
                                                    comboBox49.Items.Clear();
                                                    comboBox49.Items.AddRange(arr[1].Split(new char[] { '|' }));
                                                    if (comboBox49.Items.Count != 0)
                                                        comboBox49.SelectedIndex = 0;
                                                    break;
                                                }
                                            case "comboBox55":
                                                {
                                                    comboBox52.Items.Clear();
                                                    comboBox52.Items.AddRange(arr[1].Split(new char[] { '|' }));
                                                    if (comboBox52.Items.Count != 0)
                                                        comboBox52.SelectedIndex = 0;
                                                    break;
                                                }
                                            case "comboBox30":
                                                {
                                                    comboBox50.Items.Clear();
                                                    comboBox50.Items.AddRange(arr[1].Split(new char[] { '|' }));
                                                    if (comboBox50.Items.Count != 0)
                                                        comboBox50.SelectedIndex = 0;
                                                    break;
                                                }
                                            case "comboBox20":
                                                {
                                                    comboBox51.Items.Clear();
                                                    comboBox51.Items.AddRange(arr[1].Split(new char[] { '|' }));
                                                    if (comboBox51.Items.Count != 0)
                                                        comboBox51.SelectedIndex = 0;
                                                    break;
                                                }
                                            case "comboBox37":
                                                {
                                                    comboBox35.Items.Clear();
                                                    comboBox35.Items.AddRange(arr[1].Split(new char[] { '|' }));
                                                    if (comboBox35.Items.Count != 0)
                                                        comboBox35.SelectedIndex = 0;
                                                    break;
                                                }
                                            case "comboBox44":
                                                {
                                                    comboBox38.Items.Clear();
                                                    comboBox38.Items.AddRange(arr[1].Split(new char[] { '|' }));
                                                    if (comboBox38.Items.Count != 0)
                                                        comboBox38.SelectedIndex = 0;
                                                    break;
                                                }
                                            case "comboBox23":
                                                {
                                                    comboBox12.Items.Clear();
                                                    comboBox12.Items.AddRange(arr[1].Split(new char[] { '|' }));
                                                    if (comboBox12.Items.Count != 0)
                                                        comboBox12.SelectedIndex = 0;
                                                    break;
                                                }
                                            case "comboBox46":
                                                {
                                                    comboBox17.Items.Clear();
                                                    comboBox17.Items.AddRange(arr[1].Split(new char[] { '|' }));
                                                    if (comboBox17.Items.Count != 0)
                                                        comboBox17.SelectedIndex = 0;
                                                    break;
                                                }
                                            case "comboBox69":
                                                {
                                                    comboBox68.Items.Clear();
                                                    comboBox68.Items.AddRange(arr[1].Split(new char[] { '|' }));
                                                    if (comboBox68.Items.Count != 0)
                                                        comboBox68.SelectedIndex = 0;
                                                    break;
                                                }
                                            case "comboBox74":
                                                {
                                                    comboBox73.Items.Clear();
                                                    comboBox73.Items.AddRange(arr[1].Split(new char[] { '|' }));
                                                    if (comboBox73.Items.Count != 0)
                                                        comboBox73.SelectedIndex = 0;
                                                    break;
                                                }
                                            case "comboBox76":
                                                {
                                                    comboBox75.Items.Clear();
                                                    comboBox75.Items.AddRange(arr[1].Split(new char[] { '|' }));
                                                    if (comboBox75.Items.Count != 0)
                                                        comboBox75.SelectedIndex = 0;
                                                    break;
                                                }
                                            case "comboBox71":
                                                {
                                                    comboBox70.Items.Clear();
                                                    comboBox70.Items.AddRange(arr[1].Split(new char[] { '|' }));
                                                    if (comboBox70.Items.Count != 0)
                                                        comboBox70.SelectedIndex = 0;
                                                    break;
                                                }
                                        }
                                        break;
                                    }
                                case "give_students_names":
                                    {
                                        switch (arr[2])
                                        {
                                            case "comboBox2":
                                                {
                                                    comboBox9.Items.Clear();
                                                    comboBox9.Items.AddRange(arr[1].Split(new char[] { '|' }));
                                                    if (comboBox9.Items.Count != 0)
                                                        comboBox9.SelectedIndex = 0;
                                                    message = "get_elective_disciplines_names!" + comboBox34.Text;
                                                    data = Encoding.Unicode.GetBytes(message);
                                                    MyStream.GetMyStream().Write(data, 0, data.Length);
                                                    break;
                                                }
                                            case "comboBox40":
                                                {
                                                    comboBox5.Items.Clear();
                                                    comboBox5.Items.AddRange(arr[1].Split(new char[] { '|' }));
                                                    if (comboBox5.Items.Count != 0 && (string)comboBox5.Items[0] != "")
                                                        comboBox5.SelectedIndex = 0;
                                                    break;
                                                }
                                            case "comboBox42":
                                                {
                                                    comboBox6.Items.Clear();
                                                    comboBox6.Items.AddRange(arr[1].Split(new char[] { '|' }));
                                                    if (comboBox6.Items.Count != 0 && (string)comboBox6.Items[0] != "")
                                                        comboBox6.SelectedIndex = 0;
                                                    break;
                                                }
                                            case "comboBox26":
                                                {
                                                    comboBox27.Items.Clear();
                                                    comboBox27.Items.AddRange(arr[1].Split(new char[] { '|' }));
                                                    if (comboBox27.Items.Count != 0)
                                                        comboBox27.SelectedIndex = 0;
                                                    break;
                                                }
                                            case "comboBox29":
                                                {
                                                    comboBox28.Items.Clear();
                                                    comboBox28.Items.AddRange(arr[1].Split(new char[] { '|' }));
                                                    if (comboBox28.Items.Count != 0)
                                                        comboBox28.SelectedIndex = 0;
                                                    break;
                                                }
                                            case "comboBox54":
                                                {
                                                    comboBox53.Items.Clear();
                                                    comboBox53.Items.AddRange(arr[1].Split(new char[] { '|' }));
                                                    if (comboBox53.Items.Count != 0)
                                                        comboBox53.SelectedIndex = 0;
                                                    break;
                                                }
                                            case "comboBox19":
                                                {
                                                    comboBox18.Items.Clear();
                                                    comboBox18.Items.AddRange(arr[1].Split(new char[] { '|' }));
                                                    if (comboBox18.Items.Count != 0)
                                                        comboBox18.SelectedIndex = 0;
                                                    message = "get_elective_assessments_results_table!" + comboBox19.Text;
                                                    data = Encoding.Unicode.GetBytes(message);
                                                    MyStream.GetMyStream().Write(data, 0, data.Length);
                                                    break;
                                                }
                                            case "comboBox72":
                                                {
                                                    comboBox67.Items.Clear();
                                                    comboBox67.Items.AddRange(arr[1].Split(new char[] { '|' }));
                                                    if (comboBox67.Items.Count != 0)
                                                        comboBox67.SelectedIndex = 0;
                                                    break;
                                                }
                                        }
                                        break;
                                    }
                                case "give_students_of_selective_disciplines":
                                    {
                                        comboBox36.Items.Clear();
                                        comboBox36.Items.AddRange(arr[1].Split(new char[] { '|' }));
                                        if (comboBox36.Items.Count != 0)
                                            comboBox36.SelectedIndex = 0;
                                        break;
                                    }
                                case "give_groups_names":
                                    {
                                        switch (arr[2])
                                        {
                                            case "comboBox34":
                                                {
                                                    comboBox2.Items.Clear();
                                                    comboBox2.Items.AddRange(arr[1].Split(new char[] { '|' }));
                                                    if (comboBox2.Items.Count != 0)
                                                        comboBox2.SelectedIndex = 0;
                                                    break;
                                                }
                                            case "comboBox47":
                                                {
                                                    comboBox40.Items.Clear();
                                                    comboBox40.Items.AddRange(arr[1].Split(new char[] { '|' }));
                                                    if (comboBox40.Items.Count != 0)
                                                        comboBox40.SelectedIndex = 0;
                                                    break;
                                                }
                                            case "comboBox48":
                                                {
                                                    comboBox42.Items.Clear();
                                                    comboBox42.Items.AddRange(arr[1].Split(new char[] { '|' }));
                                                    if (comboBox42.Items.Count != 0)
                                                        comboBox42.SelectedIndex = 0;
                                                    break;
                                                }
                                            case "comboBox49":
                                                {
                                                    comboBox26.Items.Clear();
                                                    comboBox26.Items.AddRange(arr[1].Split(new char[] { '|' }));
                                                    if (comboBox26.Items.Count != 0)
                                                        comboBox26.SelectedIndex = 0;
                                                    break;
                                                }
                                            case "comboBox50":
                                                {
                                                    comboBox29.Items.Clear();
                                                    comboBox29.Items.AddRange(arr[1].Split(new char[] { '|' }));
                                                    if (comboBox29.Items.Count != 0)
                                                        comboBox29.SelectedIndex = 0;
                                                    break;
                                                }
                                            case "comboBox51":
                                                {
                                                    comboBox19.Items.Clear();
                                                    comboBox19.Items.AddRange(arr[1].Split(new char[] { '|' }));
                                                    if (comboBox19.Items.Count != 0)
                                                        comboBox19.SelectedIndex = 0;
                                                    break;
                                                }
                                            case "comboBox52":
                                                {
                                                    comboBox54.Items.Clear();
                                                    comboBox54.Items.AddRange(arr[1].Split(new char[] { '|' }));
                                                    if (comboBox54.Items.Count != 0)
                                                        comboBox54.SelectedIndex = 0;
                                                    break;
                                                }
                                            case "comboBox12":
                                                {
                                                    comboBox16.Items.Clear();
                                                    comboBox16.Items.AddRange(arr[1].Split(new char[] { '|' }));
                                                    if (comboBox16.Items.Count != 0)
                                                        comboBox16.SelectedIndex = 0;
                                                    break;
                                                }
                                            case "comboBox17":
                                                {
                                                    comboBox45.Items.Clear();
                                                    comboBox45.Items.AddRange(arr[1].Split(new char[] { '|' }));
                                                    if (comboBox45.Items.Count != 0)
                                                        comboBox45.SelectedIndex = 0;
                                                    break;
                                                }
                                            case "comboBox70":
                                                {
                                                    comboBox66.Items.Clear();
                                                    comboBox66.Items.AddRange(arr[1].Split(new char[] { '|' }));
                                                    if (comboBox66.Items.Count != 0)
                                                        comboBox66.SelectedIndex = 0;
                                                    comboBox72.Items.Clear();
                                                    comboBox72.Items.AddRange(arr[1].Split(new char[] { '|' }));
                                                    if (comboBox72.Items.Count != 0)
                                                        comboBox72.SelectedIndex = 0;
                                                    break;
                                                }
                                        }
                                        break;
                                    }
                                case "give_elective_disciplines_names":
                                    {
                                        comboBox32.Items.Clear();
                                        comboBox32.Items.AddRange(arr[1].Split(new char[] { '|' }));
                                        if (comboBox32.Items.Count != 0)
                                            comboBox32.SelectedIndex = 0;
                                        break;
                                    }
                                case "give_rating_table":
                                    {
                                        if (arr[1].Length != 0)
                                        {
                                            string[] arr1 = arr[1].Split(new char[] { '|' });
                                            dataGridView9.Rows.Clear();
                                            dataGridView9.RowCount = arr1.Length;
                                            for (int i = 0; i < arr1.Length; i++)
                                            {
                                                string[] arr2 = arr1[i].Split(new char[] { ';' });
                                                for (int j = 0; j < arr2.Length; j++)
                                                {
                                                    dataGridView9.Rows[i].Cells[j].Value = arr2[j];
                                                }
                                            }
                                        }
                                        break;
                                    }
                                case "give_lecturers_names":
                                    {
                                        switch (arr[2])
                                        {
                                            case "comboBox38":
                                                {
                                                    comboBox15.Items.Clear();
                                                    comboBox15.Items.AddRange(arr[1].Split(new char[] { '|' }));
                                                    if (comboBox15.Items.Count != 0)
                                                        comboBox15.SelectedIndex = 0;
                                                    break;
                                                }
                                            case "comboBox35":
                                                {
                                                    comboBox10.Items.Clear();
                                                    comboBox10.Items.AddRange(arr[1].Split(new char[] { '|' }));
                                                    if (comboBox10.Items.Count != 0)
                                                        comboBox10.SelectedIndex = 0;
                                                    message = "get_department_general_disciplines!" + comboBox35.Text;
                                                    data = Encoding.Unicode.GetBytes(message);
                                                    MyStream.GetMyStream().Write(data, 0, data.Length);
                                                    break;
                                                }
                                            case "comboBox68":
                                                {
                                                    comboBox7.Items.Clear();
                                                    comboBox7.Items.AddRange(arr[1].Split(new char[] { '|' }));
                                                    if (comboBox7.Items.Count != 0)
                                                        comboBox7.SelectedIndex = 0;
                                                    break;
                                                }
                                        }
                                        break;
                                    }
                                case "give_department_general_disciplines":
                                    {
                                        comboBox21.Items.Clear();
                                        comboBox21.Items.AddRange(arr[1].Split(new char[] { '|' }));
                                        if (comboBox21.Items.Count != 0)
                                            comboBox21.SelectedIndex = 0;
                                        break;
                                    }
                                case "give_sorted_lecturers":
                                    {
                                        dataGridView5.Rows.Clear();
                                        dataGridView5.Columns.Clear();
                                        if (arr[1].Length != 0)
                                        {
                                            string[] arr1 = arr[1].Split(new char[] { '|' });
                                            string[] arr2 = arr1[0].Split(new char[] { ';' });
                                            dataGridView5.Columns.Add("lecturer_surname", "Прізвище");
                                            dataGridView5.Columns.Add("lecturer_first_name", "Ім'я");
                                            dataGridView5.Columns.Add("lecturer_patronymic_name", "По батькові");
                                            dataGridView5.Columns.Add("academic_degree", "Вчений ступінь");
                                            dataGridView5.Columns.Add("department_name", "Кафедра");
                                            dataGridView5.Columns.Add("lecturer_street", "Вулиця");
                                            dataGridView5.Columns.Add("lecturer_house", "Дім");
                                            dataGridView5.Columns.Add("lecturer_city", "Місто");
                                            dataGridView5.Columns.Add("lecturer_country", "Країна");
                                            dataGridView5.Columns.Add("lecturer_phone", "Телефон");
                                            dataGridView5.Columns.Add("lecturer_email", "E-mail");
                                            dataGridView5.RowCount = arr1.Length;
                                            for (int i = 0; i < arr1.Length; i++)
                                            {
                                                arr2 = arr1[i].Split(new char[] { ';' });
                                                for (int j = 0; j < arr2.Length; j++)
                                                {
                                                    dataGridView5.Rows[i].Cells[j].Value = arr2[j];
                                                }
                                            }
                                        }
                                        break;
                                    }
                                case "give_count_lecturers":
                                    {
                                        dataGridView5.Rows.Clear();
                                        dataGridView5.Columns.Clear();
                                        if (arr[1].Length != 0)
                                        {
                                            string[] arr1 = arr[1].Split(new char[] { '|' });
                                            string[] arr2 = arr1[0].Split(new char[] { ';' });
                                            dataGridView5.Columns.Add("academic_degree", "Вчений ступінь");
                                            dataGridView5.Columns.Add("lecturer_count", "Кількість викладачів");
                                            dataGridView5.RowCount = arr1.Length;
                                            for (int i = 0; i < arr1.Length; i++)
                                            {
                                                arr2 = arr1[i].Split(new char[] { ';' });
                                                for (int j = 0; j < arr2.Length; j++)
                                                {
                                                    dataGridView5.Rows[i].Cells[j].Value = arr2[j];
                                                }
                                            }
                                        }
                                        break;
                                    }
                                case "give_lecturers_by_degree":
                                    {
                                        dataGridView5.Rows.Clear();
                                        dataGridView5.Columns.Clear();
                                        if (arr[1].Length != 0)
                                        {
                                            string[] arr1 = arr[1].Split(new char[] { '|' });
                                            string[] arr2 = arr1[0].Split(new char[] { ';' });
                                            dataGridView5.Columns.Add("lecturer_surname", "Прізвище");
                                            dataGridView5.Columns.Add("lecturer_first_name", "Ім'я");
                                            dataGridView5.Columns.Add("lecturer_patronymic_name", "По батькові");
                                            dataGridView5.Columns.Add("academic_degree", "Вчений ступінь");
                                            dataGridView5.Columns.Add("department_name", "Кафедра");
                                            dataGridView5.Columns.Add("lecturer_street", "Вулиця");
                                            dataGridView5.Columns.Add("lecturer_house", "Дім");
                                            dataGridView5.Columns.Add("lecturer_city", "Місто");
                                            dataGridView5.Columns.Add("lecturer_country", "Країна");
                                            dataGridView5.Columns.Add("lecturer_phone", "Телефон");
                                            dataGridView5.Columns.Add("lecturer_email", "E-mail");
                                            dataGridView5.RowCount = arr1.Length;
                                            for (int i = 0; i < arr1.Length; i++)
                                            {
                                                arr2 = arr1[i].Split(new char[] { ';' });
                                                for (int j = 0; j < arr2.Length; j++)
                                                {
                                                    dataGridView5.Rows[i].Cells[j].Value = arr2[j];
                                                }
                                            }
                                        }
                                        break;
                                    }
                                case "give_lecturer_number":
                                    {
                                        dataGridView5.Rows.Clear();
                                        dataGridView5.Columns.Clear();
                                        if (arr[1].Length != 0)
                                        {
                                            string[] arr1 = arr[1].Split(new char[] { '|' });
                                            string[] arr2 = arr1[0].Split(new char[] { ';' });
                                            dataGridView5.Columns.Add("lecturer_surname", "Прізвище");
                                            dataGridView5.Columns.Add("lecturer_first_name", "Ім'я");
                                            dataGridView5.Columns.Add("lecturer_patronymic_name", "По батькові");
                                            dataGridView5.Columns.Add("lecturer_phone", "Телефон");
                                            dataGridView5.RowCount = arr1.Length;
                                            for (int i = 0; i < arr1.Length; i++)
                                            {
                                                arr2 = arr1[i].Split(new char[] { ';' });
                                                for (int j = 0; j < arr2.Length; j++)
                                                {
                                                    dataGridView5.Rows[i].Cells[j].Value = arr2[j];
                                                }
                                            }
                                        }
                                        break;
                                    }
                                case "give_lecturer_most_rearrangement_discipline":
                                    {
                                        dataGridView5.Rows.Clear();
                                        dataGridView5.Columns.Clear();
                                        if (arr[1].Length != 0)
                                        {
                                            string[] arr1 = arr[1].Split(new char[] { '|' });
                                            string[] arr2 = arr1[0].Split(new char[] { ';' });
                                            dataGridView5.Columns.Add("lecturer_surname", "Прізвище");
                                            dataGridView5.Columns.Add("lecturer_first_name", "Ім'я");
                                            dataGridView5.Columns.Add("lecturer_patronymic_name", "По батькові");
                                            dataGridView5.Columns.Add("academic_degree", "Вчений ступінь");
                                            dataGridView5.Columns.Add("department_name", "Кафедра");
                                            dataGridView5.Columns.Add("lecturer_street", "Вулиця");
                                            dataGridView5.Columns.Add("lecturer_house", "Дім");
                                            dataGridView5.Columns.Add("lecturer_city", "Місто");
                                            dataGridView5.Columns.Add("lecturer_country", "Країна");
                                            dataGridView5.Columns.Add("lecturer_phone", "Телефон");
                                            dataGridView5.Columns.Add("lecturer_email", "E-mail");
                                            dataGridView5.RowCount = arr1.Length;
                                            for (int i = 0; i < arr1.Length; i++)
                                            {
                                                arr2 = arr1[i].Split(new char[] { ';' });
                                                for (int j = 0; j < arr2.Length; j++)
                                                {
                                                    dataGridView5.Rows[i].Cells[j].Value = arr2[j];
                                                }
                                            }
                                        }
                                        break;
                                    }
                                case "give_lecturer_most_chosen_discipline":
                                    {
                                        dataGridView5.Rows.Clear();
                                        dataGridView5.Columns.Clear();
                                        if (arr[1].Length != 0)
                                        {
                                            string[] arr1 = arr[1].Split(new char[] { '|' });
                                            string[] arr2 = arr1[0].Split(new char[] { ';' });
                                            dataGridView5.Columns.Add("lecturer_surname", "Прізвище");
                                            dataGridView5.Columns.Add("lecturer_first_name", "Ім'я");
                                            dataGridView5.Columns.Add("lecturer_patronymic_name", "По батькові");
                                            dataGridView5.Columns.Add("academic_degree", "Вчений ступінь");
                                            dataGridView5.Columns.Add("department_name", "Кафедра");
                                            dataGridView5.Columns.Add("lecturer_street", "Вулиця");
                                            dataGridView5.Columns.Add("lecturer_house", "Дім");
                                            dataGridView5.Columns.Add("lecturer_city", "Місто");
                                            dataGridView5.Columns.Add("lecturer_country", "Країна");
                                            dataGridView5.Columns.Add("lecturer_phone", "Телефон");
                                            dataGridView5.Columns.Add("lecturer_email", "E-mail");
                                            dataGridView5.RowCount = arr1.Length;
                                            for (int i = 0; i < arr1.Length; i++)
                                            {
                                                arr2 = arr1[i].Split(new char[] { ';' });
                                                for (int j = 0; j < arr2.Length; j++)
                                                {
                                                    dataGridView5.Rows[i].Cells[j].Value = arr2[j];
                                                }
                                            }
                                        }
                                        break;
                                    }
                                case "give_lecturer_by_discipline":
                                    {
                                        dataGridView5.Rows.Clear();
                                        dataGridView5.Columns.Clear();
                                        if (arr[1].Length != 0)
                                        {
                                            string[] arr1 = arr[1].Split(new char[] { '|' });
                                            string[] arr2 = arr1[0].Split(new char[] { ';' });
                                            dataGridView5.Columns.Add("lecturer_surname", "Прізвище");
                                            dataGridView5.Columns.Add("lecturer_first_name", "Ім'я");
                                            dataGridView5.Columns.Add("lecturer_patronymic_name", "По батькові");
                                            dataGridView5.Columns.Add("academic_degree", "Вчений ступінь");
                                            dataGridView5.Columns.Add("department_name", "Кафедра");
                                            dataGridView5.Columns.Add("lecturer_street", "Вулиця");
                                            dataGridView5.Columns.Add("lecturer_house", "Дім");
                                            dataGridView5.Columns.Add("lecturer_city", "Місто");
                                            dataGridView5.Columns.Add("lecturer_country", "Країна");
                                            dataGridView5.Columns.Add("lecturer_phone", "Телефон");
                                            dataGridView5.Columns.Add("lecturer_email", "E-mail");
                                            dataGridView5.RowCount = arr1.Length;
                                            for (int i = 0; i < arr1.Length; i++)
                                            {
                                                arr2 = arr1[i].Split(new char[] { ';' });
                                                for (int j = 0; j < arr2.Length; j++)
                                                {
                                                    dataGridView5.Rows[i].Cells[j].Value = arr2[j];
                                                }
                                            }
                                        }
                                        break;
                                    }
                                case "give_sorted_generale_disciplines":
                                    {
                                        dataGridView6.Rows.Clear();
                                        dataGridView6.Columns.Clear();
                                        if (arr[1].Length != 0)
                                        {
                                            string[] arr1 = arr[1].Split(new char[] { '|' });
                                            string[] arr2 = arr1[0].Split(new char[] { ';' });
                                            dataGridView6.Columns.Add("discipline_name", "Назва");
                                            dataGridView6.Columns.Add("lecturer_surname", "Прізвище");
                                            dataGridView6.Columns.Add("lecturer_first_name", "Ім'я");
                                            dataGridView6.Columns.Add("lecturer_patronymic_name", "По батькові");
                                            dataGridView6.Columns.Add("hours_number", "Кількість годин");
                                            dataGridView6.Columns.Add("semester", "Семестр");
                                            dataGridView6.Columns.Add("course", "Курс");
                                            dataGridView6.Columns.Add("evaluation_form", "Форма оцінювання");
                                            dataGridView6.RowCount = arr1.Length;
                                            for (int i = 0; i < arr1.Length; i++)
                                            {
                                                arr2 = arr1[i].Split(new char[] { ';' });
                                                for (int j = 0; j < arr2.Length; j++)
                                                {
                                                    dataGridView6.Rows[i].Cells[j].Value = arr2[j];
                                                }
                                            }
                                        }
                                        break;
                                    }
                                case "give_count_generale_disciplines_by_lecturers":
                                    {
                                        dataGridView6.Rows.Clear();
                                        dataGridView6.Columns.Clear();
                                        if (arr[1].Length != 0)
                                        {
                                            string[] arr1 = arr[1].Split(new char[] { '|' });
                                            string[] arr2 = arr1[0].Split(new char[] { ';' });
                                            dataGridView6.Columns.Add("lecturer_surname", "Прізвище");
                                            dataGridView6.Columns.Add("lecturer_first_name", "Ім'я");
                                            dataGridView6.Columns.Add("lecturer_patronymic_name", "По батькові");
                                            dataGridView6.Columns.Add("generale_disciplines_count", "Кількість загальних дисциплін");
                                            dataGridView6.RowCount = arr1.Length;
                                            for (int i = 0; i < arr1.Length; i++)
                                            {
                                                arr2 = arr1[i].Split(new char[] { ';' });
                                                for (int j = 0; j < arr2.Length; j++)
                                                {
                                                    dataGridView6.Rows[i].Cells[j].Value = arr2[j];
                                                }
                                            }
                                        }
                                        break;
                                    }
                                case "give_generale_disciplines_by_lecturer_semester":
                                    {
                                        dataGridView6.Rows.Clear();
                                        dataGridView6.Columns.Clear();
                                        if (arr[1].Length != 0)
                                        {
                                            string[] arr1 = arr[1].Split(new char[] { '|' });
                                            string[] arr2 = arr1[0].Split(new char[] { ';' });
                                            dataGridView6.Columns.Add("discipline_name", "Назва");
                                            dataGridView6.Columns.Add("lecturer_surname", "Прізвище");
                                            dataGridView6.Columns.Add("lecturer_first_name", "Ім'я");
                                            dataGridView6.Columns.Add("lecturer_patronymic_name", "По батькові");
                                            dataGridView6.Columns.Add("hours_number", "Кількість годин");
                                            dataGridView6.Columns.Add("semester", "Семестр");
                                            dataGridView6.Columns.Add("course", "Курс");
                                            dataGridView6.Columns.Add("evaluation_form", "Форма оцінювання");
                                            dataGridView6.RowCount = arr1.Length;
                                            for (int i = 0; i < arr1.Length; i++)
                                            {
                                                arr2 = arr1[i].Split(new char[] { ';' });
                                                for (int j = 0; j < arr2.Length; j++)
                                                {
                                                    dataGridView6.Rows[i].Cells[j].Value = arr2[j];
                                                }
                                            }
                                        }
                                        break;
                                    }
                                case "give_choosen_disciplines_by_department_semester":
                                    {
                                        dataGridView6.Rows.Clear();
                                        dataGridView6.Columns.Clear();
                                        if (arr[1].Length != 0)
                                        {
                                            string[] arr1 = arr[1].Split(new char[] { '|' });
                                            string[] arr2 = arr1[0].Split(new char[] { ';' });
                                            dataGridView6.Columns.Add("discipline_cipher", "Шифр");
                                            dataGridView6.Columns.Add("discipline_name", "Назва");
                                            dataGridView6.Columns.Add("lecturer_surname", "Прізвище");
                                            dataGridView6.Columns.Add("lecturer_first_name", "Ім'я");
                                            dataGridView6.Columns.Add("lecturer_patronymic_name", "По батькові");
                                            dataGridView6.Columns.Add("hours_number", "Кількість годин");
                                            dataGridView6.Columns.Add("course", "Курс");
                                            dataGridView6.RowCount = arr1.Length;
                                            for (int i = 0; i < arr1.Length; i++)
                                            {
                                                arr2 = arr1[i].Split(new char[] { ';' });
                                                for (int j = 0; j < arr2.Length; j++)
                                                {
                                                    dataGridView6.Rows[i].Cells[j].Value = arr2[j];
                                                }
                                            }
                                        }
                                        break;
                                    }
                                case "give_count_generale_disciplines_by_evaluation_forms":
                                    {
                                        dataGridView6.Rows.Clear();
                                        dataGridView6.Columns.Clear();
                                        if (arr[1].Length != 0)
                                        {
                                            string[] arr1 = arr[1].Split(new char[] { '|' });
                                            string[] arr2 = arr1[0].Split(new char[] { ';' });
                                            dataGridView6.Columns.Add("evaluation_form", "Форма оцінювання");
                                            dataGridView6.Columns.Add("generale_disciplines_count", "Кількість загальних дисциплін");
                                            dataGridView6.RowCount = arr1.Length;
                                            for (int i = 0; i < arr1.Length; i++)
                                            {
                                                arr2 = arr1[i].Split(new char[] { ';' });
                                                for (int j = 0; j < arr2.Length; j++)
                                                {
                                                    dataGridView6.Rows[i].Cells[j].Value = arr2[j];
                                                }
                                            }
                                        }
                                        break;
                                    }
                                case "give_generale_disciplines_by_evaluation_form":
                                    {
                                        dataGridView6.Rows.Clear();
                                        dataGridView6.Columns.Clear();
                                        if (arr[1].Length != 0)
                                        {
                                            string[] arr1 = arr[1].Split(new char[] { '|' });
                                            string[] arr2 = arr1[0].Split(new char[] { ';' });
                                            dataGridView6.Columns.Add("discipline_name", "Назва");
                                            dataGridView6.Columns.Add("lecturer_surname", "Прізвище");
                                            dataGridView6.Columns.Add("lecturer_first_name", "Ім'я");
                                            dataGridView6.Columns.Add("lecturer_patronymic_name", "По батькові");
                                            dataGridView6.Columns.Add("hours_number", "Кількість годин");
                                            dataGridView6.Columns.Add("semester", "Семестр");
                                            dataGridView6.Columns.Add("course", "Курс");
                                            dataGridView6.Columns.Add("evaluation_form", "Форма оцінювання");
                                            dataGridView6.RowCount = arr1.Length;
                                            for (int i = 0; i < arr1.Length; i++)
                                            {
                                                arr2 = arr1[i].Split(new char[] { ';' });
                                                for (int j = 0; j < arr2.Length; j++)
                                                {
                                                    dataGridView6.Rows[i].Cells[j].Value = arr2[j];
                                                }
                                            }
                                        }
                                        break;
                                    }
                                case "give_count_students_by_education_forms":
                                    {
                                        dataGridView7.Rows.Clear();
                                        dataGridView7.Columns.Clear();
                                        if (arr[1].Length != 0)
                                        {
                                            string[] arr1 = arr[1].Split(new char[] { '|' });
                                            string[] arr2 = arr1[0].Split(new char[] { ';' });
                                            dataGridView7.Columns.Add("education_form", "Форма навчання");
                                            dataGridView7.Columns.Add("students_count", "Кількість студентів");
                                            dataGridView7.RowCount = arr1.Length;
                                            for (int i = 0; i < arr1.Length; i++)
                                            {
                                                arr2 = arr1[i].Split(new char[] { ';' });
                                                for (int j = 0; j < arr2.Length; j++)
                                                {
                                                    dataGridView7.Rows[i].Cells[j].Value = arr2[j];
                                                }
                                            }
                                        }
                                        break;
                                    }
                                case "give_active_students_information":
                                    {
                                        dataGridView7.Rows.Clear();
                                        dataGridView7.Columns.Clear();
                                        if (arr[1].Length != 0)
                                        {
                                            string[] arr1 = arr[1].Split(new char[] { '|' });
                                            string[] arr2 = arr1[0].Split(new char[] { ';' });
                                            dataGridView7.Columns.Add("student_surname", "Прізвище");
                                            dataGridView7.Columns.Add("student_first_name", "Ім'я");
                                            dataGridView7.Columns.Add("student_patronymic_name", "По батькові");
                                            dataGridView7.Columns.Add("group_cipher", "Шифр групи");
                                            dataGridView7.Columns.Add("education_form", "Форма навчання");
                                            dataGridView7.Columns.Add("student_street", "Вулиця");
                                            dataGridView7.Columns.Add("student_house", "Дім");
                                            dataGridView7.Columns.Add("student_city", "Місто");
                                            dataGridView7.Columns.Add("student_country", "Країна");
                                            dataGridView7.Columns.Add("student_current_street", "Поточна вулиця");
                                            dataGridView7.Columns.Add("student_current_house", "Поточний дім");
                                            dataGridView7.Columns.Add("student_current_city", "Поточне місто");
                                            dataGridView7.Columns.Add("student_current_country", "Поточна країна");
                                            dataGridView7.Columns.Add("student_phone", "Телефон");
                                            dataGridView7.Columns.Add("student_email", "E-mail");
                                            dataGridView7.Columns.Add("student_login", "Логін");
                                            dataGridView7.RowCount = arr1.Length;
                                            for (int i = 0; i < arr1.Length; i++)
                                            {
                                                arr2 = arr1[i].Split(new char[] { ';' });
                                                for (int j = 0; j < arr2.Length; j++)
                                                {
                                                    dataGridView7.Rows[i].Cells[j].Value = arr2[j];
                                                }
                                            }
                                        }
                                        break;
                                    }
                                case "give_most_active_student":
                                    {
                                        dataGridView7.Rows.Clear();
                                        dataGridView7.Columns.Clear();
                                        if (arr[1].Length != 0)
                                        {
                                            string[] arr1 = arr[1].Split(new char[] { '|' });
                                            string[] arr2 = arr1[0].Split(new char[] { ';' });
                                            dataGridView7.Columns.Add("student_surname", "Прізвище");
                                            dataGridView7.Columns.Add("student_first_name", "Ім'я");
                                            dataGridView7.Columns.Add("student_patronymic_name", "По батькові");
                                            dataGridView7.Columns.Add("group_cipher", "Шифр групи");
                                            dataGridView7.Columns.Add("education_form", "Форма навчання");
                                            dataGridView7.Columns.Add("student_street", "Вулиця");
                                            dataGridView7.Columns.Add("student_house", "Дім");
                                            dataGridView7.Columns.Add("student_city", "Місто");
                                            dataGridView7.Columns.Add("student_country", "Країна");
                                            dataGridView7.Columns.Add("student_current_street", "Поточна вулиця");
                                            dataGridView7.Columns.Add("student_current_house", "Поточний дім");
                                            dataGridView7.Columns.Add("student_current_city", "Поточне місто");
                                            dataGridView7.Columns.Add("student_current_country", "Поточна країна");
                                            dataGridView7.Columns.Add("student_phone", "Телефон");
                                            dataGridView7.Columns.Add("student_email", "E-mail");
                                            dataGridView7.Columns.Add("student_login", "Логін");
                                            dataGridView7.RowCount = arr1.Length;
                                            for (int i = 0; i < arr1.Length; i++)
                                            {
                                                arr2 = arr1[i].Split(new char[] { ';' });
                                                for (int j = 0; j < arr2.Length; j++)
                                                {
                                                    dataGridView7.Rows[i].Cells[j].Value = arr2[j];
                                                }
                                            }
                                        }
                                        break;
                                    }
                                case "give_fellows":
                                    {
                                        dataGridView8.Rows.Clear();
                                        dataGridView8.Columns.Clear();
                                        if (arr[1].Length != 0)
                                        {
                                            string[] arr1 = arr[1].Split(new char[] { '|' });
                                            string[] arr2 = arr1[0].Split(new char[] { ';' });
                                            dataGridView8.Columns.Add("student_surname", "Прізвище");
                                            dataGridView8.Columns.Add("student_first_name", "Ім'я");
                                            dataGridView8.Columns.Add("student_patronymic_name", "По батькові");
                                            dataGridView8.Columns.Add("final_points", "Рейтингові бали");
                                            dataGridView8.Columns.Add("rating_date", "Дата");
                                            dataGridView8.RowCount = arr1.Length;
                                            for (int i = 0; i < arr1.Length; i++)
                                            {
                                                arr2 = arr1[i].Split(new char[] { ';' });
                                                for (int j = 0; j < arr2.Length; j++)
                                                {
                                                    dataGridView8.Rows[i].Cells[j].Value = arr2[j];
                                                }
                                            }
                                        }
                                        break;
                                    }
                                case "give_advanced_fellows":
                                    {
                                        dataGridView8.Rows.Clear();
                                        dataGridView8.Columns.Clear();
                                        if (arr[1].Length != 0)
                                        {
                                            string[] arr1 = arr[1].Split(new char[] { '|' });
                                            string[] arr2 = arr1[0].Split(new char[] { ';' });
                                            dataGridView8.Columns.Add("student_surname", "Прізвище");
                                            dataGridView8.Columns.Add("student_first_name", "Ім'я");
                                            dataGridView8.Columns.Add("student_patronymic_name", "По батькові");
                                            dataGridView8.Columns.Add("final_points", "Рейтингові бали");
                                            dataGridView8.Columns.Add("rating_date", "Дата");
                                            dataGridView8.RowCount = arr1.Length;
                                            for (int i = 0; i < arr1.Length; i++)
                                            {
                                                arr2 = arr1[i].Split(new char[] { ';' });
                                                for (int j = 0; j < arr2.Length; j++)
                                                {
                                                    dataGridView8.Rows[i].Cells[j].Value = arr2[j];
                                                }
                                            }
                                        }
                                        break;
                                    }
                                case "give_scholarship_amount":
                                    {
                                        dataGridView8.Rows.Clear();
                                        dataGridView8.Columns.Clear();
                                        if (arr[1].Length != 0)
                                        {
                                            string[] arr1 = arr[1].Split(new char[] { '|' });
                                            string[] arr2 = arr1[0].Split(new char[] { ';' });
                                            dataGridView8.Columns.Add("specialty_name", "Назва спеціальності");
                                            dataGridView8.Columns.Add("sum", "Грн");
                                            dataGridView8.RowCount = arr1.Length;
                                            for (int i = 0; i < arr1.Length; i++)
                                            {
                                                arr2 = arr1[i].Split(new char[] { ';' });
                                                for (int j = 0; j < arr2.Length; j++)
                                                {
                                                    dataGridView8.Rows[i].Cells[j].Value = arr2[j];
                                                }
                                            }
                                        }
                                        break;
                                    }
                                case "elections_are_going":
                                    {
                                        if (mng.GetPosition() != "гість")
                                        {
                                            Thread thread = new Thread(() =>
                                            {
                                                MessageBox.Show("Почалися вибори дисциплін! Будь ласка, зробіть вибір 4 дисциплін!", "Попередження!", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                            });
                                            thread.Start();
                                        }
                                        else if (mng.GetPosition() == "студент")
                                        {
                                            tabPage3.Parent = tabControl1;
                                        }
                                        break;
                                    }
                                case "reelections_are_going":
                                    {
                                        if (mng.GetPosition() != "гість")
                                        {
                                            Thread thread = new Thread(() =>
                                            {
                                                MessageBox.Show("Почалися перевибори дисциплін! Будь ласка, зробіть необхідний перевибір дисциплін!", "Попередження!", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                            });
                                            thread.Start();
                                        }
                                        break;
                                    }
                                case "elections_are_over":
                                    {
                                        if (mng.GetPosition() == "студент")
                                        {
                                            tabPage3.Parent = null;
                                            Thread thread = new Thread(() =>
                                            {
                                                MessageBox.Show("Закінчилися вибори вибіркових дисциплін!", "Попередження!", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                            });
                                            thread.Start();
                                        }
                                        break;
                                    }
                                case "success_choosing_discipline":
                                    {
                                        string[] arr1 = arr[1].Split(new char[] { ';' });
                                        if (arr[2] == "successfully")
                                        {
                                            Thread thread = new Thread(() =>
                                            {
                                                MessageBox.Show($"Дисципліна {arr1[0]} {arr1[1]} {arr1[2]} семестра успішно вибрана!", "Успіх!", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                            });
                                            thread.Start();
                                        }
                                        else if (arr[2] == "failed")
                                        {
                                            Thread thread = new Thread(() =>
                                            {
                                                MessageBox.Show($"Дисципліна {arr1[0]} {arr1[1]} {arr1[2]} семестра не може бути обрана! (досягнут максимум студентів)", "Невдача!", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                            });
                                            thread.Start();
                                        }
                                        else if (arr[2] == "failed1")
                                        {
                                            Thread thread = new Thread(() =>
                                            {
                                                MessageBox.Show($"Дисципліна {arr1[0]} {arr1[1]} {arr1[2]} семестра не може бути обрана! (досягнута максимальна кількість {arr1[0]} дисциплін)", "Невдача!", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                            });
                                            thread.Start();
                                        }
                                        else
                                        {
                                            Thread thread = new Thread(() =>
                                            {
                                                MessageBox.Show($"Дисципліна {arr1[0]} {arr1[1]} {arr1[2]} семестра вже обрана!", "Невдача!", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                            });
                                            thread.Start();
                                        }
                                        break;
                                    }
                                case "success_evaluate_assessments":
                                    {
                                        string[] arr1 = arr[1].Split(new char[] { ';' });
                                        if (arr[2] == "successfully")
                                        {
                                            Thread thread = new Thread(() =>
                                            {
                                                MessageBox.Show($"Студент {arr1[0]} {arr1[1]} {arr1[2]} успішно оцінен з дисципліни {arr1[3]}!", "Успіх!", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                            });
                                            thread.Start();
                                        }
                                        else
                                        {
                                            Thread thread = new Thread(() =>
                                            {
                                                MessageBox.Show($"Студент {arr1[0]} {arr1[1]} {arr1[2]} вже був оцінен з дисципліни {arr1[3]}!", "Попередження!", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                            });
                                            thread.Start();
                                        }
                                        break;
                                    }
                                case "success_evaluate_student_activities":
                                    {
                                        string[] arr1 = arr[1].Split(new char[] { ';' });
                                        if (arr[2] == "successfully")
                                        {
                                            Thread thread = new Thread(() =>
                                            {
                                                MessageBox.Show($"Студент {arr1[0]} {arr1[1]} {arr1[2]} успішно взяв участь у заході {arr1[3]}!", "Успіх!", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                            });
                                            thread.Start();
                                        }
                                        else
                                        {
                                            Thread thread = new Thread(() =>
                                            {
                                                MessageBox.Show($"Студент {arr1[0]} {arr1[1]} {arr1[2]} вже брав участь у заході {arr1[3]}!", "Попередження!", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                            });
                                            thread.Start();
                                        }
                                        break;
                                    }
                                case "success_evaluate_exam":
                                    {
                                        string[] arr1 = arr[1].Split(new char[] { ';' });
                                        if (arr[2] == "successfully")
                                        {
                                            Thread thread = new Thread(() =>
                                            {
                                                MessageBox.Show($"Студент {arr1[0]} {arr1[1]} {arr1[2]} успішно оцінен з дисципліни {arr1[3]}!", "Успіх!", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                            });
                                            thread.Start();
                                        }
                                        else if (arr[2] == "successfully_rearrangement")
                                        {
                                            Thread thread = new Thread(() =>
                                            {
                                                MessageBox.Show($"Студент {arr1[0]} {arr1[1]} {arr1[2]} успішно оцінен з перескладання дисципліни {arr1[3]}!", "Успіх!", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                            });
                                            thread.Start();
                                        }
                                        else
                                        {
                                            Thread thread = new Thread(() =>
                                            {
                                                MessageBox.Show($"Студент {arr1[0]} {arr1[1]} {arr1[2]} вже був оцінен з перескладання дисципліни {arr1[3]}!", "Попередження!", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                            });
                                            thread.Start();
                                        }
                                        break;
                                    }
                                case "success_calculate_rating":
                                    {
                                        string[] arr1 = arr[1].Split(new char[] { ';' });
                                        if (arr[2] == "successfully")
                                        {
                                            Thread thread = new Thread(() =>
                                            {
                                                MessageBox.Show($"Рейтинг студента {arr1[0]} {arr1[1]} {arr1[2]} успішно обчислен!", "Успіх!", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                            });
                                            thread.Start();
                                        }
                                        else
                                        {
                                            Thread thread = new Thread(() =>
                                            {
                                                MessageBox.Show($"Рейтинг студента {arr1[0]} {arr1[1]} {arr1[2]} вже був обчислен!", "Попередження!", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                            });
                                            thread.Start();
                                        }
                                        break;
                                    }
                                case "give_lecturer_info":
                                    {
                                        if (arr[1].Length != 0)
                                        {
                                            string[] arr1 = arr[1].Split(new char[] { ';' });
                                            textBox10.Text = arr1[0];
                                            textBox9.Text = arr1[1];
                                            textBox8.Text = arr1[2];
                                            textBox6.Text = arr1[3];
                                            textBox5.Text = arr1[4];
                                            textBox3.Text = arr1[5];
                                            textBox7.Text = arr1[6];
                                        }
                                        break;
                                    }
                                    case "give_generale_disciplines_names":
                                    {
                                        comboBox62.Items.Clear();
                                        comboBox62.Items.AddRange(arr[1].Split(new char[] { '|' }));
                                        if (comboBox62.Items.Count != 0)
                                            comboBox62.SelectedIndex = 0;
                                        comboBox60.Items.Clear();
                                        comboBox60.Items.AddRange(arr[2].Split(new char[] { '|' }));
                                        if (comboBox60.Items.Count != 0)
                                            comboBox60.SelectedIndex = 0;
                                        break;
                                    }                                   
                                    case "give_generale_disciplines_info":
                                    {
                                        if (arr[1].Length != 0)
                                        {
                                            string[] arr1 = arr[1].Split(new char[] { ';' });
                                            comboBox60.SelectedItem = arr1[0];
                                            textBox19.Text = arr1[1];
                                            comboBox61.SelectedItem = arr1[2];
                                            comboBox59.SelectedItem = arr1[3];
                                        }
                                        break;
                                    }
                                case "give_department_elective_disciplines_names":
                                    {
                                        comboBox65.Items.Clear();
                                        comboBox65.Items.AddRange(arr[1].Split(new char[] { '|' }));
                                        if (comboBox65.Items.Count != 0)
                                            comboBox65.SelectedIndex = 0;
                                        comboBox64.Items.Clear();
                                        comboBox64.Items.AddRange(arr[2].Split(new char[] { '|' }));
                                        if (comboBox64.Items.Count != 0)
                                            comboBox64.SelectedIndex = 0;
                                        break;
                                    }
                                case "give_elective_disciplines_info":
                                    {
                                        if (arr[1].Length != 0)
                                        {
                                            string[] arr1 = arr[1].Split(new char[] { ';' });
                                            textBox15.Text = arr1[0];
                                            comboBox64.SelectedItem = arr1[1];
                                            textBox14.Text = arr1[2];
                                            comboBox63.SelectedItem = arr1[3];
                                        }
                                        break;
                                    }
                                case "give_student_info":
                                    {
                                        if (arr[1].Length != 0)
                                        {
                                            string[] arr1 = arr[1].Split(new char[] { ';' });
                                            comboBox66.SelectedItem = arr1[0];
                                            textBox18.Text = arr1[1];
                                            textBox17.Text = arr1[2];
                                            textBox16.Text = arr1[3];
                                            textBox13.Text = arr1[4];
                                            textBox12.Text = arr1[5];
                                            textBox11.Text = arr1[6];
                                        }
                                        break;
                                    }
                            }
                        }
                    };
                    Invoke(action);
                }
                catch
                {
                    MyStream.Disconnect();
                    MessageBox.Show("Підключення перервано!");
                }
            }
        }

        /*void UpdateTeachersJournalTable(string group_name)
        {
            string message = "get_teachers_journal_table!" + group_name;
            byte[] data = Encoding.Unicode.GetBytes(message);
            MyStream.GetMyStream().Write(data, 0, data.Length);
            Thread.Sleep(250);
        }*/

        void UpdateFECTable(string student_name, string faculty_name, string group_name)
        {
            string message = "get_disciplines_chosen_by_student!" + student_name.Split(' ')[0] + ";" + student_name.Split(' ')[1] + ";" + student_name.Split(' ')[2] + "!ФВК!" + faculty_name + "!" + group_name;
            byte[] data = Encoding.Unicode.GetBytes(message);
            MyStream.GetMyStream().Write(data, 0, data.Length);
            Thread.Sleep(250);
        }

        void UpdateUECTable(string student_name, string faculty_name, string group_name)
        {
            string message = "get_disciplines_chosen_by_student!" + student_name.Split(' ')[0] + ";" + student_name.Split(' ')[1] + ";" + student_name.Split(' ')[2] + "!УВК!" + faculty_name + "!" + group_name;
            byte[] data = Encoding.Unicode.GetBytes(message);
            MyStream.GetMyStream().Write(data, 0, data.Length);
            Thread.Sleep(250);
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            string message = "get_departments_names!" + comboBox1.Text + "!comboBox1";
            byte[] data = Encoding.Unicode.GetBytes(message);
            MyStream.GetMyStream().Write(data, 0, data.Length);
            Thread.Sleep(250);
        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            string message = "get_students_names!" + comboBox2.Text + "!comboBox2";
            byte[] data = Encoding.Unicode.GetBytes(message);
            MyStream.GetMyStream().Write(data, 0, data.Length);
            Thread.Sleep(250);
        }

        private void comboBox41_SelectedIndexChanged(object sender, EventArgs e)
        {
            string message = "get_departments_names!" + comboBox41.Text + "!comboBox41";
            byte[] data = Encoding.Unicode.GetBytes(message);
            MyStream.GetMyStream().Write(data, 0, data.Length);
            Thread.Sleep(250);
        }

        private void comboBox40_SelectedIndexChanged(object sender, EventArgs e)
        {
            string message = "get_students_names!" + comboBox40.Text + "!comboBox40";
            byte[] data = Encoding.Unicode.GetBytes(message);
            MyStream.GetMyStream().Write(data, 0, data.Length);
            Thread.Sleep(250);
        }

        private void comboBox43_SelectedIndexChanged(object sender, EventArgs e)
        {
            string message = "get_departments_names!" + comboBox43.Text + "!comboBox43";
            byte[] data = Encoding.Unicode.GetBytes(message);
            MyStream.GetMyStream().Write(data, 0, data.Length);
            Thread.Sleep(250);
        }

        private void comboBox42_SelectedIndexChanged(object sender, EventArgs e)
        {
            string message = "get_students_names!" + comboBox42.Text + "!comboBox42";
            byte[] data = Encoding.Unicode.GetBytes(message);
            MyStream.GetMyStream().Write(data, 0, data.Length);
            Thread.Sleep(250);
        }

        private void comboBox25_SelectedIndexChanged(object sender, EventArgs e)
        {
            string message = "get_departments_names!" + comboBox25.Text + "!comboBox25";
            byte[] data = Encoding.Unicode.GetBytes(message);
            MyStream.GetMyStream().Write(data, 0, data.Length);
            Thread.Sleep(250);
        }

        private void comboBox26_SelectedIndexChanged(object sender, EventArgs e)
        {
            string message = "get_students_names!" + comboBox26.Text + "!comboBox26";
            byte[] data = Encoding.Unicode.GetBytes(message);
            MyStream.GetMyStream().Write(data, 0, data.Length);
            Thread.Sleep(250);
        }

        private void comboBox30_SelectedIndexChanged(object sender, EventArgs e)
        {
            string message = "get_departments_names!" + comboBox30.Text + "!comboBox30";
            byte[] data = Encoding.Unicode.GetBytes(message);
            MyStream.GetMyStream().Write(data, 0, data.Length);
            Thread.Sleep(250);
        }

        private void comboBox29_SelectedIndexChanged(object sender, EventArgs e)
        {
            string message = "get_students_names!" + comboBox29.Text + "!comboBox29";
            byte[] data = Encoding.Unicode.GetBytes(message);
            MyStream.GetMyStream().Write(data, 0, data.Length);
            Thread.Sleep(250);
        }

        string request1 = "";

        private void button1_Click(object sender, EventArgs e)
        {
            string message = "";
            if (radioButton1.Checked)
            {
                if (mng.GetPosition() != "викладач")
                {
                    message = "get_sorted_students!" + comboBox2.Text + "!comboBox2";
                    request1 = "Список відсортованих студентів групи " + comboBox2.Text;
                }
                else
                {
                    message = "get_sorted_students!" + mng.GetGroup() + "!comboBox2";
                    request1 = "Список відсортованих студентів групи " + mng.GetGroup();
                }
            }
            else if (radioButton2.Checked)
            {
                if (mng.GetPosition() != "викладач")
                {
                    message = "get_grouped_students!" + comboBox2.Text;
                    request1 = "Кількість студентів групи " + comboBox2.Text + ", згрупованих по кожній формі навчання";
                }
                else
                {
                    message = "get_grouped_students!" + mng.GetGroup();
                    request1 = "Кількість студентів групи " + mng.GetGroup() + ", згрупованих по кожній формі навчання";
                }
            }
            else if (radioButton3.Checked)
            {
                if (mng.GetPosition() != "викладач")
                {
                    message = "get_foreign_students!" + comboBox2.Text + "!comboBox2";
                    request1 = "Список студентів групи " + comboBox2.Text + ", які зараз перебувають за кордоном";
                }
                else
                {
                    message = "get_foreign_students!" + mng.GetGroup() + "!comboBox2";
                    request1 = "Список студентів групи " + mng.GetGroup() + ", які зараз перебувають за кордоном";
                }
            }
            else if (radioButton4.Checked)
            {
                if (mng.GetPosition() != "викладач")
                {
                    message = "get_active_students!" + comboBox2.Text;
                    request1 = "Список студентів групи " + comboBox2.Text + ", які приймали участь в активностях ВНЗу";
                }
                else
                {
                    message = "get_active_students!" + mng.GetGroup();
                    request1 = "Список студентів групи " + mng.GetGroup() + ", які приймали участь в активностях ВНЗу";
                }
            }
            else if (radioButton5.Checked)
            {
                message = "get_student_selected_disciplines!" + comboBox9.Text;
                request1 = "Список дисциплін, які обрав студент " + comboBox9.Text;
            }
            else if (radioButton42.Checked)
            {
                if (comboBox4.Text == "за кафедрою")
                {
                    message = "get_semester_department_selected_disciplines!" + comboBox33.Text + ";" + comboBox34.Text;
                    request1 = "Список дисциплін " + comboBox33.Text + " семестра, які обрали на кафедрі " + comboBox34.Text;
                }
                else
                {
                    message = "get_semester_faculty_selected_disciplines!" + comboBox33.Text + ";" + comboBox1.Text;
                    request1 = "Список дисциплін " + comboBox33.Text + " семестра, які обрали на факультеті " + comboBox1.Text;
                }
            }
            else if (radioButton41.Checked)
            {
                message = "get_students_chosen_selected_discipline!" + comboBox32.Text;
                request1 = "Список студентів, що обрали дисципліну " + comboBox32.Text;
            }
            byte[] data = Encoding.Unicode.GetBytes(message);
            MyStream.GetMyStream().Write(data, 0, data.Length);
            Thread.Sleep(250);
        }

        private void comboBox5_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (mng.GetPosition() != "викладач")
                UpdateFECTable(comboBox5.Text, comboBox41.Text, comboBox40.Text);
            else
                UpdateFECTable(comboBox5.Text, mng.GetFacultyName(), mng.GetGroup());
        }

        private void comboBox6_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (mng.GetPosition() != "викладач")
                UpdateUECTable(comboBox6.Text, comboBox43.Text, comboBox42.Text);
            else
                UpdateUECTable(comboBox6.Text, mng.GetFacultyName(), mng.GetGroup());
        }

        private void comboBox39_SelectedIndexChanged(object sender, EventArgs e)
        {
            string message = "get_students_of_selective_disciplines!" + comboBox39.Text;
            byte[] data = Encoding.Unicode.GetBytes(message);
            MyStream.GetMyStream().Write(data, 0, data.Length);
            Thread.Sleep(250);
        }

        private void comboBox34_SelectedIndexChanged(object sender, EventArgs e)
        {
            string message = "get_groups_names!" + comboBox34.Text + "!comboBox34";
            byte[] data = Encoding.Unicode.GetBytes(message);
            MyStream.GetMyStream().Write(data, 0, data.Length);
            Thread.Sleep(250);
        }

        private void comboBox20_SelectedIndexChanged(object sender, EventArgs e)
        {
            string message = "get_departments_names!" + comboBox20.Text + "!comboBox20";
            byte[] data = Encoding.Unicode.GetBytes(message);
            MyStream.GetMyStream().Write(data, 0, data.Length);
            Thread.Sleep(250);
        }

        private void comboBox19_SelectedIndexChanged(object sender, EventArgs e)
        {
            string message = "get_students_names!" + comboBox19.Text + "!comboBox19";
            byte[] data = Encoding.Unicode.GetBytes(message);
            MyStream.GetMyStream().Write(data, 0, data.Length);
            Thread.Sleep(250);
        }

        private void comboBox24_SelectedIndexChanged(object sender, EventArgs e)
        {
            string message = "get_general_assessments_results_table!" + comboBox24.Text;
            byte[] data = Encoding.Unicode.GetBytes(message);
            MyStream.GetMyStream().Write(data, 0, data.Length);
            Thread.Sleep(250);
        }

        private void comboBox31_SelectedIndexChanged(object sender, EventArgs e)
        {
            string message = "get_exam_results_table!" + comboBox31.Text;
            byte[] data = Encoding.Unicode.GetBytes(message);
            MyStream.GetMyStream().Write(data, 0, data.Length);
            Thread.Sleep(250);
        }

        private void comboBox47_SelectedIndexChanged(object sender, EventArgs e)
        {
            string message = "get_groups_names!" + comboBox47.Text + "!comboBox47";
            byte[] data = Encoding.Unicode.GetBytes(message);
            MyStream.GetMyStream().Write(data, 0, data.Length);
            Thread.Sleep(250);
        }

        private void comboBox48_SelectedIndexChanged(object sender, EventArgs e)
        {
            string message = "get_groups_names!" + comboBox48.Text + "!comboBox48";
            byte[] data = Encoding.Unicode.GetBytes(message);
            MyStream.GetMyStream().Write(data, 0, data.Length);
            Thread.Sleep(250);
        }

        private void comboBox49_SelectedIndexChanged(object sender, EventArgs e)
        {
            string message = "get_groups_names!" + comboBox49.Text + "!comboBox49";
            byte[] data = Encoding.Unicode.GetBytes(message);
            MyStream.GetMyStream().Write(data, 0, data.Length);
            Thread.Sleep(250);
        }

        private void comboBox50_SelectedIndexChanged(object sender, EventArgs e)
        {
            string message = "get_groups_names!" + comboBox50.Text + "!comboBox50";
            byte[] data = Encoding.Unicode.GetBytes(message);
            MyStream.GetMyStream().Write(data, 0, data.Length);
            Thread.Sleep(250);
        }

        private void comboBox51_SelectedIndexChanged(object sender, EventArgs e)
        {
            string message = "get_groups_names!" + comboBox51.Text + "!comboBox51";
            byte[] data = Encoding.Unicode.GetBytes(message);
            MyStream.GetMyStream().Write(data, 0, data.Length);
            Thread.Sleep(250);
        }

        private void comboBox37_SelectedIndexChanged(object sender, EventArgs e)
        {
            string message = "get_departments_names!" + comboBox37.Text + "!comboBox37";
            byte[] data = Encoding.Unicode.GetBytes(message);
            MyStream.GetMyStream().Write(data, 0, data.Length);
            Thread.Sleep(250);
        }

        private void comboBox44_SelectedIndexChanged(object sender, EventArgs e)
        {
            string message = "get_departments_names!" + comboBox44.Text + "!comboBox44";
            byte[] data = Encoding.Unicode.GetBytes(message);
            MyStream.GetMyStream().Write(data, 0, data.Length);
            Thread.Sleep(250);
        }

        private void comboBox23_SelectedIndexChanged(object sender, EventArgs e)
        {
            string message = "get_departments_names!" + comboBox23.Text + "!comboBox23";
            byte[] data = Encoding.Unicode.GetBytes(message);
            MyStream.GetMyStream().Write(data, 0, data.Length);
            Thread.Sleep(250);
        }

        private void comboBox12_SelectedIndexChanged(object sender, EventArgs e)
        {
            string message = "get_groups_names!" + comboBox12.Text + "!comboBox12";
            byte[] data = Encoding.Unicode.GetBytes(message);
            MyStream.GetMyStream().Write(data, 0, data.Length);
            Thread.Sleep(250);
        }

        private void comboBox46_SelectedIndexChanged(object sender, EventArgs e)
        {
            string message = "get_departments_names!" + comboBox46.Text + "!comboBox46";
            byte[] data = Encoding.Unicode.GetBytes(message);
            MyStream.GetMyStream().Write(data, 0, data.Length);
            Thread.Sleep(250);
        }

        private void comboBox17_SelectedIndexChanged(object sender, EventArgs e)
        {
            string message = "get_groups_names!" + comboBox17.Text + "!comboBox17";
            byte[] data = Encoding.Unicode.GetBytes(message);
            MyStream.GetMyStream().Write(data, 0, data.Length);
            Thread.Sleep(250);
        }

        private void comboBox36_SelectedIndexChanged(object sender, EventArgs e)
        {
            string message = "get_elective_assessments_results_table!" + comboBox39.Text;
            byte[] data = Encoding.Unicode.GetBytes(message);
            MyStream.GetMyStream().Write(data, 0, data.Length);
            Thread.Sleep(250);
        }

        private void dataGridView3_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            richTextBox1.Text = FEC_description[dataGridView3.CurrentRow.Index];
        }

        private void dataGridView4_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            richTextBox2.Text = UEC_description[dataGridView4.CurrentRow.Index];
        }

        private void comboBox38_SelectedIndexChanged(object sender, EventArgs e)
        {
            string message = "get_lecturers_names!" + comboBox38.Text + "!comboBox38";
            byte[] data = Encoding.Unicode.GetBytes(message);
            MyStream.GetMyStream().Write(data, 0, data.Length);
            Thread.Sleep(250);
        }

        private void comboBox35_SelectedIndexChanged(object sender, EventArgs e)
        {
            string message = "get_lecturers_names!" + comboBox35.Text + "!comboBox35";
            byte[] data = Encoding.Unicode.GetBytes(message);
            MyStream.GetMyStream().Write(data, 0, data.Length);
            Thread.Sleep(250);
        }

        string request2 = "";

        private void completeLecturer_Click(object sender, EventArgs e)
        {
            string message = "";
            if (radioButton13.Checked)
            {
                message = "get_sorted_lecturers!" + comboBox35.Text;
                request2 = "Список відсортованих викладачів кафедри " + comboBox35.Text;
            }
            else if (radioButton11.Checked)
            {
                message = "get_count_lecturers!" + comboBox35.Text;
                request2 = "Кількість викладачів кафедри " + comboBox35.Text + ", згрупованих по кожному вченому ступеню";
            }
            else if (radioButton10.Checked)
            {
                message = "get_lecturers_by_degree!" + comboBox35.Text + ";" + comboBox11.Text;
                request2 = "Список викладачів кафедри " + comboBox35.Text + ", які мають вчений ступінь " + comboBox11.Text;
            }
            else if (radioButton9.Checked)
            {
                message = "get_lecturer_number!" + comboBox10.Text.Split(' ')[0] + ";" + comboBox10.Text.Split(' ')[1] + ";" + comboBox10.Text.Split(' ')[2];
                request2 = "Номер викладача " + comboBox10.Text;
            }
            else if (radioButton7.Checked)
            {
                message = "get_lecturer_most_rearrangement_discipline!" + comboBox35.Text;
                request2 = "Інформація про викладача, з дисципліни якого найбільше перескладають екзамен на кафедрі " + comboBox35.Text;
            }
            else if (radioButton8.Checked)
            {
                message = "get_lecturer_most_chosen_discipline!" + comboBox35.Text;
                request2 = "Інформація про викладача, вибіркову дисципліну якого обрали найбільше студентів на кафедрі " + comboBox35.Text;
            }
            else if (radioButton40.Checked)
            {
                message = "get_lecturer_by_discipline!" + comboBox21.Text;
                request2 = "Інформація про викладача, який веде дисципліну " + comboBox21.Text;
            }
            byte[] data = Encoding.Unicode.GetBytes(message);
            MyStream.GetMyStream().Write(data, 0, data.Length);
            Thread.Sleep(250);
        }

        string request3 = "";

        private void completeDisciplines_Click(object sender, EventArgs e)
        {
            string message = "";
            if (radioButton22.Checked)
            {
                message = "get_sorted_generale_disciplines!" + comboBox38.Text;
                request3 = "Список відсортованих основних дисциплін кафедри " + comboBox38.Text;
            }
            else if (radioButton21.Checked)
            {
                message = "get_count_generale_disciplines_by_lecturers!" + comboBox38.Text;
                request3 = "Кількість основних дисциплін кафедри " + comboBox38.Text + ", згрупованих по кожному викладачу";
            }
            else if (radioButton20.Checked)
            {
                message = "get_generale_disciplines_by_lecturer_semester!" + comboBox15.Text.Split(' ')[0] + ";" + comboBox15.Text.Split(' ')[1] + ";" + comboBox15.Text.Split(' ')[2] + ";" + comboBox22.Text;
                request3 = "Список основних дисциплін, які викладає " + comboBox15.Text + " у " + comboBox22.Text + " семестрі";
            }
            else if (radioButton19.Checked)
            {
                message = "get_choosen_disciplines_by_department_semester!" + comboBox38.Text + ";" + comboBox14.Text;
                request3 = "Список обраних вибіркових дисциплін, які викладаються на кафедрі " + comboBox38.Text + " у " + comboBox14.Text + " семестрі";
            }
            else if (radioButton14.Checked)
            {
                message = "get_count_generale_disciplines_by_evaluation_forms!" + comboBox38.Text;
                request3 = "Кількість основних дисциплін кафедри " + comboBox38.Text + ", згрупованих по кожній формі оцінювання";
            }
            else if (radioButton15.Checked)
            {
                message = "get_generale_disciplines_by_evaluation_form!" + comboBox38.Text + ";" + comboBox13.Text;
                request3 = "Список основних дисциплін кафедри " + comboBox38.Text + " із формою оцінювання " + comboBox13.Text;
            }
            byte[] data = Encoding.Unicode.GetBytes(message);
            MyStream.GetMyStream().Write(data, 0, data.Length);
            Thread.Sleep(250);
        }

        string request4 = "";

        private void completeStudent_Click(object sender, EventArgs e)
        {
            string message = "";
            if (radioButton30.Checked)
            {
                message = "get_sorted_students!" + comboBox16.Text + "!comboBox16";
                request4 = "Список відсортованих студентів за прізвищем групи " + comboBox16.Text;
            }
            else if (radioButton23.Checked)
            {
                message = "get_count_students_by_education_forms!" + comboBox16.Text;
                request4 = "Кількість студентів групи " + comboBox16.Text + ", згрупованих по кожній формі навчання";
            }
            else if (radioButton24.Checked)
            {
                message = "get_foreign_students!" + comboBox16.Text + "!comboBox16";
                request4 = "Список студентів групи " + comboBox16.Text + ", які зараз перебуваютьза кордоном";
            }
            else if (radioButton28.Checked)
            {
                message = "get_active_students_information!" + comboBox16.Text;
                request4 = "Список студентів групи " + comboBox16.Text + ", які приймали участь в активностях ВНЗу";
            }
            else if (radioButton27.Checked)
            {
                message = "get_most_active_student!" + comboBox16.Text;
                request4 = "Інформація про студента групи " + comboBox16.Text + ", який найбільше приймав участь в активностях ВНЗу";
            }
            byte[] data = Encoding.Unicode.GetBytes(message);
            MyStream.GetMyStream().Write(data, 0, data.Length);
            Thread.Sleep(250);
        }

        string request5 = "";

        private void completeResult_Click(object sender, EventArgs e)
        {
            string message = "";
            if (radioButton32.Checked)
            {
                message = "get_fellows!" + comboBox45.Text;
                request5 = "Список студентів груп " + comboBox45.Text.Remove(comboBox45.Text.Length - 2) + ", які матимуть стипендію";
            }
            else if (radioButton31.Checked)
            {
                message = "get_advanced_fellows!" + comboBox45.Text;
                request5 = "Список студентів груп " + comboBox45.Text.Remove(comboBox45.Text.Length - 2) + ", які матимуть підвищену стипендію";
            }
            else if (radioButton36.Checked)
            {
                message = "get_scholarship_amount!" + comboBox45.Text;
                request5 = "Загальна сума стипендії, яку отримають студенти груп " + comboBox45.Text.Remove(comboBox45.Text.Length - 2);
            }
            byte[] data = Encoding.Unicode.GetBytes(message);
            MyStream.GetMyStream().Write(data, 0, data.Length);
            Thread.Sleep(250);
        }

        private void button6_Click(object sender, EventArgs e)
        {
            string message = "start_elections!";
            byte[] data = Encoding.Unicode.GetBytes(message);
            MyStream.GetMyStream().Write(data, 0, data.Length);
            Thread.Sleep(250);
        }

        private void button23_Click(object sender, EventArgs e)
        {
            UpdateFECTable(mng.GetName(), mng.GetFacultyName(), mng.GetGroup());
        }

        private void button24_Click(object sender, EventArgs e)
        {
            UpdateUECTable(mng.GetName(), mng.GetFacultyName(), mng.GetGroup());
        }

        private void button5_Click(object sender, EventArgs e)
        {
            string message = "start_reelections!";
            byte[] data = Encoding.Unicode.GetBytes(message);
            MyStream.GetMyStream().Write(data, 0, data.Length);
            Thread.Sleep(250);
        }

        private void button4_Click(object sender, EventArgs e)
        {
            string message = "end_elections!";
            byte[] data = Encoding.Unicode.GetBytes(message);
            MyStream.GetMyStream().Write(data, 0, data.Length);
            Thread.Sleep(250);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            string message = "";
            if (mng.GetPosition() == "студент")
            {
                message = "choose_discipline!" + mng.GetName().Split(' ')[0] + ";" + mng.GetName().Split(' ')[1] + ";" + mng.GetName().Split(' ')[2] + ";" + comboBox3.Text + ";" + comboBox57.Text + ";awaits;ФВК";
                byte[] data = Encoding.Unicode.GetBytes(message);
                MyStream.GetMyStream().Write(data, 0, data.Length);
                Thread.Sleep(250);
            }
            else
            {
                message = "choose_discipline!" + comboBox5.Text.Split(' ')[0] + ";" + comboBox5.Text.Split(' ')[1] + ";" + comboBox5.Text.Split(' ')[2] + ";" + comboBox3.Text + ";" + comboBox57.Text + ";awaits;ФВК";
                byte[] data = Encoding.Unicode.GetBytes(message);
                MyStream.GetMyStream().Write(data, 0, data.Length);
                Thread.Sleep(250);
            }
        }

        private void button14_Click(object sender, EventArgs e)
        {
            string message = "";
            if (mng.GetPosition() == "студент")
            {
                message = "choose_discipline!" + mng.GetName().Split(' ')[0] + ";" + mng.GetName().Split(' ')[1] + ";" + mng.GetName().Split(' ')[2] + ";" + comboBox8.Text + ";" + comboBox58.Text + ";awaits;УВК";
                byte[] data = Encoding.Unicode.GetBytes(message);
                MyStream.GetMyStream().Write(data, 0, data.Length);
                Thread.Sleep(250);
            }
            else
            {
                message = "choose_discipline!" + comboBox6.Text.Split(' ')[0] + ";" + comboBox6.Text.Split(' ')[1] + ";" + comboBox6.Text.Split(' ')[2] + ";" + comboBox8.Text + ";" + comboBox58.Text + ";awaits;УВК";
                byte[] data = Encoding.Unicode.GetBytes(message);
                MyStream.GetMyStream().Write(data, 0, data.Length);
                Thread.Sleep(250);
            }
        }

        private void button16_Click(object sender, EventArgs e)
        {
            string message = "evaluate_assessments!" + comboBox27.Text.Split(' ')[0] + ";" + comboBox27.Text.Split(' ')[1] + ";" + comboBox27.Text.Split(' ')[2] + ";" + comboBox24.Text + ";" + textBox1.Text;
            byte[] data = Encoding.Unicode.GetBytes(message);
            MyStream.GetMyStream().Write(data, 0, data.Length);
            Thread.Sleep(250);
        }

        private void button18_Click(object sender, EventArgs e)
        {
            string message = "evaluate_exam!" + comboBox28.Text.Split(' ')[0] + ";" + comboBox28.Text.Split(' ')[1] + ";" + comboBox28.Text.Split(' ')[2] + ";" + comboBox31.Text + ";" + textBox2.Text;
            byte[] data = Encoding.Unicode.GetBytes(message);
            MyStream.GetMyStream().Write(data, 0, data.Length);
            Thread.Sleep(250);
        }

        private void button20_Click(object sender, EventArgs e)
        {
            string message = "evaluate_elective_assessments!" + comboBox36.Text.Split(' ')[0] + ";" + comboBox36.Text.Split(' ')[1] + ";" + comboBox36.Text.Split(' ')[2] + ";" + comboBox39.Text + ";" + textBox4.Text;
            byte[] data = Encoding.Unicode.GetBytes(message);
            MyStream.GetMyStream().Write(data, 0, data.Length);
            Thread.Sleep(250);
        }

        private void button15_Click(object sender, EventArgs e)
        {
            string message = "calculate_rating!" + comboBox18.Text.Split(' ')[0] + ";" + comboBox18.Text.Split(' ')[1] + ";" + comboBox18.Text.Split(' ')[2];
            byte[] data = Encoding.Unicode.GetBytes(message);
            MyStream.GetMyStream().Write(data, 0, data.Length);
            Thread.Sleep(250);
        }

        private void comboBox52_SelectedIndexChanged(object sender, EventArgs e)
        {
            string message = "get_groups_names!" + comboBox52.Text + "!comboBox52";
            byte[] data = Encoding.Unicode.GetBytes(message);
            MyStream.GetMyStream().Write(data, 0, data.Length);
            Thread.Sleep(250);
        }

        private void comboBox54_SelectedIndexChanged(object sender, EventArgs e)
        {
            string message = "get_students_names!" + comboBox54.Text + "!comboBox54";
            byte[] data = Encoding.Unicode.GetBytes(message);
            MyStream.GetMyStream().Write(data, 0, data.Length);
            Thread.Sleep(250);
        }

        private void comboBox56_SelectedIndexChanged(object sender, EventArgs e)
        {
            string message = "get_student_activities_table!" + comboBox56.Text;
            byte[] data = Encoding.Unicode.GetBytes(message);
            MyStream.GetMyStream().Write(data, 0, data.Length);
            Thread.Sleep(250);
        }

        private void comboBox55_SelectedIndexChanged(object sender, EventArgs e)
        {
            string message = "get_departments_names!" + comboBox55.Text + "!comboBox55";
            byte[] data = Encoding.Unicode.GetBytes(message);
            MyStream.GetMyStream().Write(data, 0, data.Length);
            Thread.Sleep(250);
        }

        private void button25_Click(object sender, EventArgs e)
        {
            string message = "evaluate_student_activities!" + comboBox53.Text.Split(' ')[0] + ";" + comboBox53.Text.Split(' ')[1] + ";" + comboBox53.Text.Split(' ')[2] + ";" + comboBox56.Text;
            byte[] data = Encoding.Unicode.GetBytes(message);
            MyStream.GetMyStream().Write(data, 0, data.Length);
            Thread.Sleep(250);
        }

        private void comboBox57_SelectedIndexChanged(object sender, EventArgs e)
        {
            comboBox3.Items.Clear();
            List<string> temp = new List<string>();
            foreach (var item in FEC_disciplines)
            {
                if (comboBox57.Text == item[1])
                    temp.Add(item[0]);
            }
            comboBox3.Items.AddRange(temp.ToArray());
            if (comboBox3.Items.Count != 0)
            {
                comboBox3.SelectedIndex = 0;
            }
        }

        private void comboBox58_SelectedIndexChanged(object sender, EventArgs e)
        {
            comboBox8.Items.Clear();
            List<string> temp = new List<string>();
            foreach (var item in UEC_disciplines)
            {
                if (comboBox58.Text == item[1])
                    temp.Add(item[0]);
            }
            comboBox8.Items.AddRange(temp.ToArray());
            if (comboBox8.Items.Count != 0)
            {
                comboBox8.SelectedIndex = 0;
            }
        }

        private void comboBox69_SelectedIndexChanged(object sender, EventArgs e)
        {
            string message = "get_departments_names!" + comboBox69.Text + "!comboBox69";
            byte[] data = Encoding.Unicode.GetBytes(message);
            MyStream.GetMyStream().Write(data, 0, data.Length);
            Thread.Sleep(250);
        }

        private void comboBox68_SelectedIndexChanged(object sender, EventArgs e)
        {
            string message = "get_lecturers_names!" + comboBox68.Text + "!comboBox68";
            byte[] data = Encoding.Unicode.GetBytes(message);
            MyStream.GetMyStream().Write(data, 0, data.Length);
            Thread.Sleep(250);
        }

        private void comboBox7_SelectedIndexChanged(object sender, EventArgs e)
        {
            string message = "get_lecturer_info!" + comboBox7.Text.Split(' ')[0] + ";" + comboBox7.Text.Split(' ')[1] + ";" + comboBox7.Text.Split(' ')[2];
            byte[] data = Encoding.Unicode.GetBytes(message);
            MyStream.GetMyStream().Write(data, 0, data.Length);
            Thread.Sleep(250);
        }

        private void comboBox71_SelectedIndexChanged(object sender, EventArgs e)
        {
            string message = "get_departments_names!" + comboBox71.Text + "!comboBox71";
            byte[] data = Encoding.Unicode.GetBytes(message);
            MyStream.GetMyStream().Write(data, 0, data.Length);
            Thread.Sleep(250);
        }

        private void comboBox70_SelectedIndexChanged(object sender, EventArgs e)
        {
            string message = "get_groups_names!" + comboBox70.Text + "!comboBox70";
            byte[] data = Encoding.Unicode.GetBytes(message);
            MyStream.GetMyStream().Write(data, 0, data.Length);
            Thread.Sleep(250);
        }

        private void comboBox72_SelectedIndexChanged(object sender, EventArgs e)
        {
            string message = "get_students_names!" + comboBox72.Text + "!comboBox72";
            byte[] data = Encoding.Unicode.GetBytes(message);
            MyStream.GetMyStream().Write(data, 0, data.Length);
            Thread.Sleep(250);
        }

        private void comboBox67_SelectedIndexChanged(object sender, EventArgs e)
        {
            string message = "get_student_info!" + comboBox67.Text.Split(' ')[0] + ";" + comboBox67.Text.Split(' ')[1] + ";" + comboBox67.Text.Split(' ')[2];
            byte[] data = Encoding.Unicode.GetBytes(message);
            MyStream.GetMyStream().Write(data, 0, data.Length);
            Thread.Sleep(250);
        }

        private void comboBox74_SelectedIndexChanged(object sender, EventArgs e)
        {
            string message = "get_departments_names!" + comboBox74.Text + "!comboBox74";
            byte[] data = Encoding.Unicode.GetBytes(message);
            MyStream.GetMyStream().Write(data, 0, data.Length);
            Thread.Sleep(250);
        }

        private void comboBox73_SelectedIndexChanged(object sender, EventArgs e)
        {
            string message = "get_generale_disciplines_names!" + comboBox73.Text;
            byte[] data = Encoding.Unicode.GetBytes(message);
            MyStream.GetMyStream().Write(data, 0, data.Length);
            Thread.Sleep(250);
        }

        private void comboBox62_SelectedIndexChanged(object sender, EventArgs e)
        {
            string message = "get_generale_disciplines_info!" + comboBox62.Text;
            byte[] data = Encoding.Unicode.GetBytes(message);
            MyStream.GetMyStream().Write(data, 0, data.Length);
            Thread.Sleep(250);
        }

        private void comboBox76_SelectedIndexChanged(object sender, EventArgs e)
        {
            string message = "get_departments_names!" + comboBox76.Text + "!comboBox76";
            byte[] data = Encoding.Unicode.GetBytes(message);
            MyStream.GetMyStream().Write(data, 0, data.Length);
            Thread.Sleep(250);
        }

        private void comboBox75_SelectedIndexChanged(object sender, EventArgs e)
        {
            string message = "get_department_elective_disciplines_names!" + comboBox75.Text;
            byte[] data = Encoding.Unicode.GetBytes(message);
            MyStream.GetMyStream().Write(data, 0, data.Length);
            Thread.Sleep(250);
        }

        private void comboBox65_SelectedIndexChanged(object sender, EventArgs e)
        {
            string message = "get_elective_disciplines_info!" + comboBox65.Text;
            byte[] data = Encoding.Unicode.GetBytes(message);
            MyStream.GetMyStream().Write(data, 0, data.Length);
            Thread.Sleep(250);
        }

        private void button27_Click(object sender, EventArgs e)
        {
            string message = "update_lecturer!" + comboBox7.Text.Split(' ')[0] + ";" + comboBox7.Text.Split(' ')[1] + ";" + comboBox7.Text.Split(' ')[2] + ";" + textBox10.Text + ";" + textBox9.Text + ";" + textBox8.Text + ";" + textBox6.Text + ";" + textBox5.Text + ";" + textBox3.Text + ";" + textBox7.Text;
            byte[] data = Encoding.Unicode.GetBytes(message);
            MyStream.GetMyStream().Write(data, 0, data.Length);
            Thread.Sleep(250);
        }

        private void button28_Click(object sender, EventArgs e)
        {
            string message = "update_general_discipline!" + comboBox62.Text + ";" + comboBox60.Text + ";" + textBox19.Text + ";" + comboBox61.Text + ";" + comboBox59.Text;
            byte[] data = Encoding.Unicode.GetBytes(message);
            MyStream.GetMyStream().Write(data, 0, data.Length);
            Thread.Sleep(250);
        }

        private void button29_Click(object sender, EventArgs e)
        {
            string message = "update_elective_discipline!" + comboBox65.Text + ";" + comboBox64.Text + ";" + textBox14.Text + ";" + comboBox63.Text;
            byte[] data = Encoding.Unicode.GetBytes(message);
            MyStream.GetMyStream().Write(data, 0, data.Length);
            Thread.Sleep(250);
        }

        private void button30_Click(object sender, EventArgs e)
        {
            string message = "update_student!" + comboBox67.Text.Split(' ')[0] + ";" + comboBox67.Text.Split(' ')[1] + ";" + comboBox67.Text.Split(' ')[2] + ";" + comboBox66.Text + ";" + textBox18.Text + ";" + textBox17.Text + ";" + textBox16.Text + ";" + textBox13.Text + ";" + textBox12.Text + ";" + textBox11.Text;
            byte[] data = Encoding.Unicode.GetBytes(message);
            MyStream.GetMyStream().Write(data, 0, data.Length);
            Thread.Sleep(250);
        }
    }
}
