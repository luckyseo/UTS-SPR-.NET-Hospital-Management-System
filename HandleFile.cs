namespace dotNET_Assignment1_25515368
{
    public static class HandleFile
    {

        public static Dictionary<string, User> getDataFromFile(string path) //txt -> instantiate and stores at UserList Dictionary<string, User>
        {
            int count_key = 0;
            FileStream file = new FileStream(path, FileMode.Open, FileAccess.Read);
            Dictionary<string, User> UserList = new Dictionary<string, User>();
            try
            {
                using (StreamReader txtfile = new StreamReader(file)) //Discpose() is called after this block
                {
                    string row;
                    while ((row = txtfile.ReadLine()) != null)
                    {
                        if(string.IsNullOrWhiteSpace(row)) //skip empty line
                        {
                            continue;
                        }

              

                        string[] parse = row.Split(',');

                        if (parse.Length < 5) continue; // skip malformed lines
                        string id = parse[0]; 
                        string pw = parse[1]; 
                        string role = parse[2]; 
                        string firstName = parse[3];
                        string lastName = parse[4];
                        string email = parse.Length > 5 ? parse[5] : "";
                        string phone = parse.Length > 5 ? parse[6] : "";
                        string address = parse.Length > 5 ? parse[7] : "";
                        //string myDoctorID = parse.Length > 5 ? parse[8].Trim() : "";

                        //string email = parse[5];string phone = parse[6]; string address= parse[7] ;
                        //User user = new User(firstName,lastName,id,pw); 
                        User user;
                        if (role.Equals("Admin")) { user = new Admin(firstName, lastName, id, pw); }
                        else if (role.Equals("Doctor"))
                        {
                            user = new Doctor(firstName, lastName, id, pw);
                            //user= (Doctor)user;
                            user.Email = email;
                            user.Phone = phone;
                            user.Address = address;

                        }
                        else
                        {
                            user = new Patient(firstName, lastName, id, pw);
                            //user = (Patient)user;
                            user.Email = email;
                            user.Phone = phone;
                            user.Address = address;
                            //  user.myDoctorID = myDoctorID;
                        }
                        UserList.Add(user.ID, user);

                    }
                }

            }
            catch (FileNotFoundException)
            {
                Console.WriteLine("File not exist");
            }
            file.Close();
            return UserList;
        }//end of GetDataFromFile
        
        public static List<Appointment> getAppointmentFromFile(string path) //txt-> instantiate appointments
        {
            FileStream file = new FileStream(path, FileMode.Open, FileAccess.Read);
            List<Appointment> AppointmentList = new List<Appointment>();

            //This is to see the appointment file content
            string printfile = File.ReadAllText(path);
            //Console.WriteLine("this is the appointment txt file {0}", printfile);
            try
            {
                using (StreamReader txtfile = new StreamReader(file))
                {
                    string row;
                    while ((row = txtfile.ReadLine()) != null)
                    {
                        string[] parse = row.Split(',');

                        string DoctorId = parse[0].Trim();
                        string DoctorFirstName = parse[1];
                        string DoctorLastName = parse[2];

                        string PatientId = parse[3].Trim();
                        string PatientFirstName = parse[4];
                        string PatientLastName = parse[5];

                        string Description = parse[6];

                        Appointment appointment = new Appointment();
                        appointment.DoctorId = DoctorId;
                        appointment.DoctorFirstName = DoctorFirstName;
                        appointment.DoctorLastName = DoctorLastName;
                        appointment.PatientId = PatientId;
                        appointment.PatientFirstName = PatientFirstName;
                        appointment.PatientLastName = PatientLastName;
                        appointment.Description = Description;
                        AppointmentList.Add(appointment);
                    }

                }

            }
            catch (FileNotFoundException)
            {
                Console.WriteLine("File not exist");
            }
            file.Close();
            return AppointmentList;
        }
        
        //this method list all appointments by particular doctor/patient    
        public static List<Appointment> getAppointmentsById(List<Appointment> AppointmentList, string Id, string role)
        {
            List<Appointment> myAppointments = new List<Appointment>();

            foreach (var temp in AppointmentList)
            {

                if (role == "Doctor" && temp.DoctorId == Id) //when list all patients of particular doctor
                {
                    myAppointments.Add(temp);
                }
                else if (role == "Patient" && temp.PatientId == Id)
                { //when list all appointments of particular patient
                    myAppointments.Add(temp);
                }
            }
            return myAppointments;
        }
        
        //this method list all patients/doctors
        public static Dictionary<string, User> getUserByRole(Dictionary<string, User> DB, string role) //filter by role
        {
            Dictionary<string, User> filteredUserList = new Dictionary<string, User>();
            foreach (var data in DB)
            {
            
                if (string.Equals(data.Value.Role, role))
                {
                    filteredUserList.Add(data.Key, data.Value);
                }
            }
            return filteredUserList;
        }//end of getUserList
        
        public static void printUserDetails(Dictionary<string, User> UserList) //print list with details

        {
            Console.WriteLine($"Name               | Email Address         | Phone       | Address             |");
            Console.WriteLine($"--------------------------------------------------------------------------------");

            foreach (var data in UserList)
            {
                User user = data.Value;
                Console.WriteLine($"{user.firstName} {user.lastName}     |{user.Email}        |{user.Phone}        |{user.Address}         ");
            }
        }
        
        public static void printUserDetails(User user) //print one user from getUserById with details

        {
            Console.WriteLine($"Name               | Email Address         | Phone       | Address             |");
            Console.WriteLine($"--------------------------------------------------------------------------------");

            Console.WriteLine($"{user.firstName} {user.lastName} |{user.Email}    |{user.Phone}   |{user.Address}    ");

        }

        //this method list all user details
        public static User getUserById(Dictionary<string, User> UserList, string Id)
        { //find user by ID
            foreach (var data in UserList)
            {
                User user = data.Value;
                if (string.Equals(user.ID, Id))
                {
                    return user;
                }
            }
            return null;
        }
        //for the appointment part

    }//end of HandleFile
}