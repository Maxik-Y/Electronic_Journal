using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace Client
{
    class Management
    {
        private string name;
        private string lecturer_department;
        private string login;
        private string position;
        private string group;
        private string faculty;
        //private static NetworkStream stream;
        //private static TcpClient client;
        private StringBuilder builder;
        private int bytes;

        public Management (string _login)
        {
            login = _login;
            builder = new StringBuilder();
            bytes = 0;
            SetPosition();
        }

        public string GetLogin()
        {
            return login;
        }

        public void SetName(string _student_name)
        {
            name = _student_name;
        }

        public string GetName()
        {
            return name;
        }

        public void SetLecturerDepartment(string _lecturer_department)
        {
            lecturer_department = _lecturer_department;
        }

        public string GetLecturerDepartment()
        {
            return lecturer_department;
        }

        public void SetPosition()
        {
            string message = "get_position!" + login;
            byte[] data = Encoding.Unicode.GetBytes(message);
            MyStream.GetMyStream().Write(data, 0, data.Length);
            while (!message.Contains("give_position!"))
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
            position = message.Split('!')[1];
        }

        public string GetPosition()
        {
            return position;
        }

        public void SetGroup(string _group)
        {
            group = _group;
        }

        public string GetGroup()
        {
            return group;
        }

        public string[] GetGroupNames(string department_name)
        {
            string message = "get_groups_names!" + department_name;
            byte[] data = Encoding.Unicode.GetBytes(message);
            MyStream.GetMyStream().Write(data, 0, data.Length);
            while (!message.Contains("give_groups_names!"))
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
            string[] arr = message.Split(new char[] { '!' })[1].Split(new char[] { '|' });
            return arr;
        }

        public string[] GetTeachersJournal(string group_name)
        {
            string message = "get_teachers_journal_table!" + group_name;
            byte[] data = Encoding.Unicode.GetBytes(message);
            MyStream.GetMyStream().Write(data, 0, data.Length);
            while (!message.Contains("give_teachers_journal_table!"))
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
            return message.Split(new char[] { '!' });
        }

        public string[] GetFEC(string faculty_name, string group_name)
        {
            string message = "get_FEC_table!" + faculty_name + ";" + group_name;
            byte[] data = Encoding.Unicode.GetBytes(message);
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
            return message.Split(new char[] { '!' });
        }

        public string[] GetUEC(string faculty_name, string group_name)
        {
            string message = "get_UEC_table!" + faculty_name + ";" + group_name;
            byte[] data = Encoding.Unicode.GetBytes(message);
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
            return message.Split(new char[] { '!' });
        }

        public string[] GetGeneralAssessmentsResultsTable(string discipline_name)
        {
            string message = "get_general_assessments_results_table!" + discipline_name;
            byte[] data = Encoding.Unicode.GetBytes(message);
            MyStream.GetMyStream().Write(data, 0, data.Length);
            while (!message.Contains("give_general_assessments_results_table!"))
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
            return message.Split(new char[] { '!' });
        }

        public string[] GetExamResultsTable(string discipline_name)
        {
            string message = "get_exam_results_table!" + discipline_name;
            byte[] data = Encoding.Unicode.GetBytes(message);
            MyStream.GetMyStream().Write(data, 0, data.Length);
            while (!message.Contains("give_exam_results_table!"))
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
            return message.Split(new char[] { '!' });
        }

        public string[] GetExamRearrangementTable(string discipline_name)
        {
            string message = "get_exam_rearrangement_table!" + discipline_name;
            byte[] data = Encoding.Unicode.GetBytes(message);
            MyStream.GetMyStream().Write(data, 0, data.Length);
            while (!message.Contains("give_exam_rearrangement_table!"))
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
            return message.Split(new char[] { '!' });
        }

        public string[] GetElectiveAssessmentsResultsTable(string discipline_name)
        {
            string message = "get_elective_assessments_results_table!" + discipline_name;
            byte[] data = Encoding.Unicode.GetBytes(message);
            MyStream.GetMyStream().Write(data, 0, data.Length);
            while (!message.Contains("give_elective_assessments_results_table!"))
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
            return message.Split(new char[] { '!' });
        }

        public string[] GetElectiveDisciplinesNames(string department_name)
        {
            string message = "get_elective_disciplines_names!" + department_name;
            byte[] data = Encoding.Unicode.GetBytes(message);
            MyStream.GetMyStream().Write(data, 0, data.Length);
            while (!message.Contains("give_elective_disciplines_names!"))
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
            return message.Split(new char[] { '!' })[1].Split(new char[] { '|' });
        }

        public string[] GetStudentsOfSelectiveDisciplines(string discipline_name)
        {
            string message = "get_students_of_selective_disciplines!" + discipline_name;
            byte[] data = Encoding.Unicode.GetBytes(message);
            MyStream.GetMyStream().Write(data, 0, data.Length);
            while (!message.Contains("give_students_of_selective_disciplines!"))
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
            return message.Split(new char[] { '!' })[1].Split(new char[] { '|' });
        }

        public string[] GetDepartmentsNames(string faculty_name)
        {
            string message = "get_departments_names!" + faculty_name;
            byte[] data = Encoding.Unicode.GetBytes(message);
            MyStream.GetMyStream().Write(data, 0, data.Length);
            while (!message.Contains("give_departments_names!"))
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
            return message.Split(new char[] { '!' })[1].Split(new char[] { '|' });
        }

        public string[] GetRatingTable(string group_name)
        {
            string message = "get_rating_table!" + group_name;
            byte[] data = Encoding.Unicode.GetBytes(message);
            MyStream.GetMyStream().Write(data, 0, data.Length);
            while (!message.Contains("give_rating_table!"))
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
            return message.Split(new char[] { '!' })[1].Split(new char[] { '|' });
        }

        public string[] GetDisciplinesChosenByStudent(string student_name)
        {
            string message = "get_disciplines_chosen_by_student!" + student_name.Split(' ')[0] + ";" + student_name.Split(' ')[1] + ";" + student_name.Split(' ')[2];
            byte[] data = Encoding.Unicode.GetBytes(message);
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
            return message.Split(new char[] { '!' })[1].Split(new char[] { '|' });
        }

        public string[] GetSemesterDepartmentSelectedDisciplines(string semester, string department)
        {
            string message = "get_semester_department_selected_disciplines!" + semester + ";" + department;
            byte[] data = Encoding.Unicode.GetBytes(message);
            MyStream.GetMyStream().Write(data, 0, data.Length);
            while (!message.Contains("give_semester_department_selected_disciplines!"))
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
            return message.Split(new char[] { '!' })[1].Split(new char[] { '|' });
        }

        public string IfElectionsAvailable()
        {
            string message = "if_elections_available!";
            byte[] data = Encoding.Unicode.GetBytes(message);
            MyStream.GetMyStream().Write(data, 0, data.Length);
            while (!message.Contains("return_elections_available!"))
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
            return message.Split(new char[] { '!' })[1];
        }

        public string[] GetStudentsNames(string group_name)
        {
            string message = "get_students_names!" + group_name;
            byte[] data = Encoding.Unicode.GetBytes(message);
            MyStream.GetMyStream().Write(data, 0, data.Length);
            while (!message.Contains("give_students_names!"))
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
            return message.Split(new char[] { '!' })[1].Split(new char[] { '|' });
        }

        public void SetFacultyName()
        {
            string message = "get_faculty_name!" + login + ";" + position;
            byte[] data = Encoding.Unicode.GetBytes(message);
            MyStream.GetMyStream().Write(data, 0, data.Length);
            while (!message.Contains("give_faculty_name!"))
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
            faculty = message.Split(new char[] { '!' })[1];
        }

        public string GetFacultyName()
        {
            return faculty;
        }
    }
}
