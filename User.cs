namespace dotNET_Assignment1_25515368
{

    public class User //This is a base class for Doctor/Paitent/Admin
    {
        public string lastName;
        public string firstName;
        public string preferredName = "null";
        private string Id;
        private string password;
        private string email, address, phone = "null";
        private string role = "";

        public User() { }
        public User(string firstName, string lastName, string Id, string password)
        {
            this.firstName = firstName;
            this.lastName = lastName;
            this.preferredName = "";
            this.ID = Id;
            this.Password = password;
        }

        //overloading contructor with preferredName
        public User(string firstName, string lastName, string preferredName, string Id, string password)
        {
            this.firstName = firstName;
            this.lastName = lastName;
            this.preferredName = preferredName;
            this.ID = Id;
            this.Password = password;
        }
        public string ID { get; set; }
        public string Password { get; set; }
        public string Email { get; set; }
        public string Address { get; set; }
        public string Phone { get; set; }

        public virtual string Role { get; } = "null";

    }
    
    public class Doctor : User
    {
       // public string role = "Doctor";
        public Doctor() { }
        public Doctor(string firstName, string lastName, string Id, string password) : base(firstName, lastName, Id, password) { }
        public Doctor(string firstName, string lastName, string preferredName, string Id, string password) : base(firstName, lastName, preferredName, Id, password) { }
        public override string Role { get; } = "Doctor";

        public void showMyAppointments(List<Appointment> Appointments)
        {
            Console.WriteLine($"Doctor               | Patient         | Descriptions                          |");
            Console.WriteLine($"--------------------------------------------------------------------------------");
            foreach (var data in Appointments)
            {
                if (data.DoctorId == this.ID)
                {
                    Console.WriteLine($"{data.DoctorFirstName} {data.DoctorLastName}     |{data.PatientFirstName} {data.PatientLastName}    |{data.Description}    ");
                }
            }

        }

        public void showMyPatients(List<Appointment> Appointments, Dictionary<string, User> Patients)
        {

            if (Appointments == null || Appointments.Count == 0)
            {
                Console.WriteLine("There are no appointments");
                return;
            }
            else if (Patients == null || Patients.Count == 0) {
                Console.WriteLine("There are no Patients");
                return;
            }
            List<Appointment> myAppointments = new List<Appointment>();
            List<Patient> myPatients = new List<Patient>();
           
            foreach (var data in Appointments)
            {
                if (this.ID == data.DoctorId)
                {
                    myAppointments.Add(data);
                }
                if (this.ID == data.DoctorId && (myPatients.Contains((Patient)HandleFile.getUserById(Patients, data.PatientId)) == false))
                {
                    myPatients.Add((Patient)HandleFile.getUserById(Patients, data.PatientId));
                }
            }
            //Console.WriteLine($"List of Patients: {myPatients.Count}");

            if (myAppointments.Count == 0)
            {
                Console.WriteLine("You have no patients");
            }else if (myPatients.Count == 0)
            {
                Console.WriteLine("You have no patients");
            }
            else
            {
                Console.WriteLine($"Patient               | Doctor        | Email Address              | Phone               |Address                         |");
                Console.WriteLine($"---------------------------------------------------------------------------------------------------------------------------");
                foreach (var data in myPatients)
                {
                    Console.WriteLine($"{data.firstName} {data.lastName} | {this.firstName} {this.lastName}    |{data.Email}             |{data.Phone}          |{data.Address}");
                }
            }
        }
        
        public void showAppointmentsWithPatients(List<Appointment> Appointments, Dictionary<string, User> Patients, string PatientID)
        {
            List<Appointment> myAppointments = new List<Appointment>();

            try
            {
                
                if (HandleFile.getUserById(Patients, PatientID) == null)
                {
                    Console.WriteLine($"User NotFound \n");
                    return;
                }
                else 
                {
                    User getPatient = new Patient();
                    getPatient = HandleFile.getUserById(Patients, PatientID);

                    foreach (var data in Appointments)
                    {
                        if (this.ID == data.DoctorId && getPatient.ID == data.PatientId)
                        {
                            myAppointments.Add(data);
                        }
                    }
                    if (myAppointments.Count == 0)
                    {
                        Console.WriteLine("You have no Appointments with this patient");
                    }
                    else
                    {
                        Console.WriteLine($"Doctor               | Patient         | Descriptions                          |");
                        Console.WriteLine($"--------------------------------------------------------------------------------");
                        foreach (var data in myAppointments)
                        {
                            Console.WriteLine($"{data.DoctorFirstName} {data.DoctorLastName}     |{data.PatientFirstName} {data.PatientLastName}    |{data.Description}    ");
                        }
                    }
                 }
            }
            catch (NullReferenceException e)
            {
                Console.WriteLine("Wrong Patient input");
            }



        }

    }

    public class Patient : User
    {
       // public string role = "Patient";
        public bool hasDoctor = false;

        public Patient() { }
        public Patient(string firstName, string lastName, string Id, string password) : base(firstName, lastName, Id, password) { }

        public Patient(string firstName, string lastName, string preferredName, string Id, string password) : base(firstName, lastName, preferredName, Id, password) { }
        public override string Role { get; } = "Patient";
        public string myDoctorID = "";
        public Doctor? myDoctor = null;

        public void MyDoctor(Dictionary<string, User> Doctors, string DoctorId)
        {
            myDoctor = (Doctor)HandleFile.getUserById(Doctors, DoctorId);
        }
        
        public void showMyDoctorDetail(ReturnOptionChoice OptionChoice)
        {
            string path = "DOTNET_Hospital_List.txt";
            Dictionary<string, User> UserList = new Dictionary<string, User>();
            UserList = HandleFile.getDataFromFile(path);

            Dictionary<string, User> Doctors = new Dictionary<string, User>();
            Doctors = HandleFile.getUserByRole(UserList, "Doctor");
            //Console.WriteLine("List of Doctors: ");
            /*foreach (var data in Doctors)
            {
                //Doctor user = (Doctor)data.Value;
                
                Console.WriteLine($"{data.Value.firstName} {data.Value.lastName}      ");
            }*/

            List<Appointment> Appointments = new List<Appointment>();
            Appointments = HandleFile.getAppointmentFromFile("DOTNET_AppointmentList.txt");

          
                foreach (var data in Appointments) //if the patients has appointment with a doctor, patient is registered with the doctor
                {
                    if (this.ID == data.PatientId)
                    {
                        myDoctorID = data.DoctorId;
                        myDoctor = (Doctor)HandleFile.getUserById(Doctors, myDoctorID);
                        this.hasDoctor = true;
                        break;
                    }
                }
               
            
            if (this.hasDoctor)
            {
                /* foreach (var data in Appointments)
                 {
                     if (this.ID == data.PatientId)
                     {
                         myDoctorID = data.DoctorId;
                         myDoctor = (Doctor)HandleFile.getUserById(Doctors, myDoctorID);
                         this.hasDoctor = true;
                         Console.WriteLine("Your Doctor: ");
                         Console.WriteLine($"{myDoctor.firstName} {myDoctor.lastName}     |{myDoctor.Email}        |{myDoctor.Phone}        |{myDoctor.Address}         ");
                         break;
                     }
                 } */
               
                Console.WriteLine("Your Doctor: ");
                Console.WriteLine($"{myDoctor.firstName} {myDoctor.lastName}     |{myDoctor.Email}        |{myDoctor.Phone}        |{myDoctor.Address}         ");
                //break;

            }
            else
            {
                Console.WriteLine("You are not registered with any doctor");
                Console.WriteLine("Please choose which doctor you would like to register with");
                int index = 0;
                foreach (var data in Doctors)
                {
                    Doctor user = (Doctor)data.Value;
                    Console.WriteLine($"{index + 1} {user.firstName} {user.lastName}     |{user.Email}        |{user.Phone}        |{user.Address}         ");
                    index++;
                }
                Console.WriteLine("Please choose a doctor: ");
                int choice = OptionChoice(Doctors.Count);
                myDoctor = Doctors[Doctors.Keys.ElementAt(choice - 1)] as Doctor;

                this.hasDoctor = true;
            }
        }
        
        public void showMyAppointments(List<Appointment> Appointments)
        {
            List<Appointment> myAppointments = new List<Appointment>();
            foreach (var data in Appointments)
            {
                if (this.ID.Equals(data.PatientId))
                {
                    myAppointments.Add(data);
                }
            }

            if (myAppointments.Count == 0)
            {
                Console.WriteLine("You have no appointments");
            }
            else
            {
                Console.WriteLine($"Doctor               | Patient         | Descriptions                          |");
                Console.WriteLine($"--------------------------------------------------------------------------------");
                foreach (var data in myAppointments)
                {
                    Console.WriteLine($"{data.DoctorFirstName} {data.DoctorLastName}     |{data.PatientFirstName} {data.PatientLastName}    |{data.Description}    ");
                }
            }

        }
        
        public void BookAppointment(ReturnOptionChoice OptionChoice)
        {
            string path = "DOTNET_Hospital_List.txt";
            Dictionary<string, User> UserList = new Dictionary<string, User>();
            UserList = HandleFile.getDataFromFile(path);

            Dictionary<string, User> Doctors = new Dictionary<string, User>();
            Doctors = HandleFile.getUserByRole(UserList, "Doctor");

            Dictionary<string, User> Patients = new Dictionary<string, User>();
            Patients = HandleFile.getUserByRole(UserList, "Patient");

            if (this.hasDoctor==false)
            {
                List<Appointment> Appointments = new List<Appointment>();
                Appointments = HandleFile.getAppointmentFromFile("DOTNET_AppointmentList.txt");
                foreach (var data in Appointments)
                {
                    if (this.ID.Equals(data.PatientId))
                    {
                        myDoctorID = data.DoctorId;
                        myDoctor = (Doctor)HandleFile.getUserById(Doctors, myDoctorID);
                        hasDoctor = true;
                    }
                }
            }

            if (this.hasDoctor == false)
            {
                Console.WriteLine("You are not registered with any doctor! Please choose which doctor you would like to register with");
                int index = 0;
                foreach (var data in Doctors)
                {
                    User user = data.Value;
                    Console.WriteLine($"{index + 1} {user.firstName} {user.lastName}     |{user.Email}        |{user.Phone}        |{user.Address}         ");
                    index++;
                }
                Console.WriteLine("Please choose a doctor: ");
                int choice = OptionChoice(Doctors.Count);
                myDoctor = Doctors[Doctors.Keys.ElementAt(choice - 1)] as Doctor;
                //MyDoctor(Doctors,DoctorID);
                hasDoctor = true;
            }

            Console.WriteLine($"You are booking an new appointment with Dr.{myDoctor.firstName} {myDoctor.lastName}");
            Console.Write("Descruption of the appointment: ");
            string description = Console.ReadLine();
            string NewAppointment = $"{myDoctor.ID},{myDoctor.firstName},{myDoctor.lastName},{ID},{firstName},{lastName},{description}\n";
            try
            {
                File.AppendAllText("DOTNET_AppointmentList.txt", NewAppointment);
            }
            catch (Exception e)
            {
                Console.WriteLine("Failed to book an appointment");
                Console.WriteLine(e.Message);
            }
            Console.WriteLine("THe appointment has been booked successfully");
        }
    }

    public class Admin : User
    {
        public string role = "Admin";
        public Admin(string firstName, string lastName, string Id, string password) : base(firstName, lastName, Id, password) { }
        public Admin(string firstName, string lastName, string preferredName, string Id, string password) : base(firstName, lastName, preferredName, Id, password) { }
        public override string Role { get; } = "Admin";

        public void AddUser(string role)
        {
            string NewUserInfo = "";
            if (role.Equals("Doctor"))
            {
                Console.WriteLine("Reigstering a new doctor with the DOTNET Hospital management System");
                Console.Write("First Name: ");
                string fristName = Console.ReadLine();
                Console.Write("Last Name: ");
                string lastName = Console.ReadLine();
                Console.Write("Email: ");
                string Email = Console.ReadLine();
                Console.Write("Phone: ");
                string Phone = Console.ReadLine();
                Console.Write("Address:");
                string Address = Console.ReadLine();
                Console.Write("ID: ");
                string ID = Console.ReadLine();
                Console.Write("Password: ");
                string pw = Console.ReadLine();

                Doctor newDoctor = new Doctor(fristName, lastName, ID, pw);
                newDoctor.Email = Email;
                newDoctor.Address = Address;
                newDoctor.Phone = Phone;
                Console.WriteLine($"Dr {newDoctor.firstName} added to the System!\n");
                NewUserInfo = $"\n{newDoctor.ID},{newDoctor.Password},{newDoctor.Role},{newDoctor.firstName},{newDoctor.lastName},{newDoctor.Email},{newDoctor.Phone},{newDoctor.Address}";

            }
            else if (role.Equals("Patient"))
            {
                Console.WriteLine("Reigstering a new patient with the DOTNET Hospital management System");
                Console.Write("First Name: ");
                string fristName = Console.ReadLine();
                Console.Write("Last Name: ");
                string lastName = Console.ReadLine();
                Console.Write("Email: ");
                string Email = Console.ReadLine();
                Console.Write("Phone: ");
                string Phone = Console.ReadLine();
                Console.Write("Address:");
                string Address = Console.ReadLine();
                Console.Write("ID: ");
                string ID = Console.ReadLine();
                Console.Write("Password: ");
                string pw = Console.ReadLine();

                Patient newPatient = new Patient(fristName, lastName, ID, pw);
                newPatient.Email = Email;
                newPatient.Address = Address;
                newPatient.Phone = Phone;

                Console.WriteLine($"Dr {newPatient.firstName} added to the System!\n");
                NewUserInfo = $"\n{newPatient.ID},{newPatient.Password},{newPatient.Role},{newPatient.firstName},{newPatient.lastName},{newPatient.Email},{newPatient.Phone},{newPatient.Address},{newPatient.myDoctor}";
            }
            string path = "DOTNET_Hospital_List.txt";
            //FileStream updateDB = new FileStream(path, FileMode.Append, FileAccess.ReadWrite);
            //updateDB.Close();

            File.AppendAllText(path, NewUserInfo);
        }

    }
}