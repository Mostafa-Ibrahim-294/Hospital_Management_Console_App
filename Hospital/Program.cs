using Hospital.Data;
using Hospital.Model;
using Hospital.Services;

namespace Hospital
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                using (AppDbContext context = new AppDbContext())
                {
                    MainMenu(context);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        static void MainMenu(AppDbContext context)
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("========= Hospital Management System =========\n");
                Console.WriteLine("1. Manage Departments");
                Console.WriteLine("2. Manage Doctors");
                Console.WriteLine("3. Manage Patients");
                Console.WriteLine("4. Manage Rooms");
                Console.WriteLine("5. Manage Appointments");
                Console.WriteLine("6. Manage Admissions");
                Console.WriteLine("7. Manage Prescriptions");
                Console.WriteLine("\n0. Exit");
                Console.WriteLine("---------------------------------------------");
                Console.Write("Enter your choice: ");

                int.TryParse(Console.ReadLine() , out int choice);

                switch (choice)
                {
                    case 1:
                        ManageDepartmentsMenu(context);
                        break;
                    case 2:
                        ManageDoctorsMenu(context);
                        break;
                    case 3:
                        ManagePatientsMenu(context);
                        break;
                    case 4:
                        ManageRoomsMenu(context);
                        break;
                    case 5:
                        ManageAppointmentsMenu(context);
                        break;
                    case 6:
                        ManageAdmissionsMenu(context);
                        break;
                    case 7:
                        ManagePrescriptionsMenu(context);
                        break;
                    case 0:
                        Console.WriteLine("Exiting...");
                        return;
                    default:
                        Console.WriteLine("Invalid input. Press any key to continue...");
                        Console.ReadKey();
                        break;
                }
            }
        }

        static void ManageDepartmentsMenu(AppDbContext context)
        {
            Console.Clear();
            Console.WriteLine("--- Manage Departments ---");
            Console.WriteLine("1. Add Department");
            Console.WriteLine("2. View All Departments");
            Console.WriteLine("3. Update Department");
            Console.WriteLine("4. Delete Department");
            Console.WriteLine("0. Back");
            Console.Write("Enter your choice: ");
            int.TryParse(Console.ReadLine(), out int choice);
            DepartmentService departmentService = new DepartmentService(context);
            switch (choice)
            {
                case 1:
                    Console.WriteLine("enter name of new Dept");
                    string name = Console.ReadLine()!;
                    departmentService.AddDepartment(name);
                    break;
                case 2:
                    Console.WriteLine("Viewing All Departments...");
                    departmentService.ViewAllDepartments();
                    break;
                case 3:
                    Console.WriteLine("Updating Department...");
                    Console.WriteLine("enter Id of Dept");
                    if(int.TryParse(Console.ReadLine(), out int id))
                    {
                        Console.WriteLine("enter new name of Dept");
                        string newName = Console.ReadLine()!;
                        departmentService.UpdateDepartment(id, newName);
                    }
                    else
                    {
                        Console.WriteLine("Invalid ID. Press any key to continue...");
                        Console.ReadKey();
                        return;
                    }
                       
                        break;
                case 4:
                    Console.WriteLine("Deleting Department...");
                    Console.WriteLine("enter Id of Dept");
                    if (int.TryParse(Console.ReadLine(), out int deleteId))
                    {
                        departmentService.DeleteDepartment(deleteId);
                    }
                    else
                    {
                        Console.WriteLine("Invalid ID. Press any key to continue...");
                        Console.ReadKey();
                        return;
                    }

                    break;
                case 0:
                    return; // Go back to main menu
                default:
                    Console.WriteLine("Invalid choice. Press any key to continue...");
                    Console.ReadKey();
                    break;
            }

            Console.ReadLine(); 
        }

        static void ManageDoctorsMenu(AppDbContext context)
        {
            Console.Clear();
            Console.WriteLine("--- Manage Doctors ---");
            Console.WriteLine("1. Add Doctor");
            Console.WriteLine("2. View All Doctors");
            Console.WriteLine("3. Update Doctor");
            Console.WriteLine("4. Delete Doctor");
            Console.WriteLine("0. Back");
            Console.Write("Enter your choice: ");
            int.TryParse(Console.ReadLine(), out int choice);
            DoctorServices doctorService = new DoctorServices(context);
            switch (choice)
            {
                case 1:
                    Console.WriteLine("Adding New Doctor...");
                    Console.Write("Enter Doctor Name: ");
                    string name = Console.ReadLine()!;
                    Console.Write("Enter Specialization: ");
                    string specialization = Console.ReadLine()!;
                    Console.Write("Enter Phone Number (optional): ");
                    string? phoneNumber = Console.ReadLine();
                    Console.Write("Enter Department ID: ");
                    if (int.TryParse(Console.ReadLine(), out int departmentId))
                    {
                        doctorService.AddDoctor(name, specialization, phoneNumber, departmentId);
                    }
                    else
                    {
                        Console.WriteLine("Invalid Department ID. Press any key to continue...");
                        Console.ReadKey();
                        return;
                    }
                    break;
                case 2:
                    Console.WriteLine("Viewing All Doctors...");
                    doctorService.ViewAllDoctors();
                    break;
                case 3:
                    Console.WriteLine("Updating Doctor...");
                    Console.Write("Enter Doctor ID: ");
                    if (int.TryParse(Console.ReadLine(), out int id))
                    {
                        Console.Write("Enter New Name: ");
                        string newName = Console.ReadLine()!;
                        Console.Write("Enter New Specialization: ");
                        string newSpecialization = Console.ReadLine()!;
                        Console.Write("Enter New Phone Number (optional): ");
                        string? newPhoneNumber = Console.ReadLine();
                        Console.Write("Enter New Department ID: ");
                        if (int.TryParse(Console.ReadLine(), out int newDepartmentId))
                        {
                            doctorService.UpdateDoctor(id, newName, newSpecialization, newPhoneNumber, newDepartmentId);
                        }
                        else
                        {
                            Console.WriteLine("Invalid Department ID. Press any key to continue...");
                            Console.ReadKey();
                            return;
                        }
                    }
                    else
                    {
                        Console.WriteLine("Invalid ID. Press any key to continue...");
                        Console.ReadKey();
                        return;
                    }

                    break;
                case 4:
                    Console.WriteLine("Deleting Doctor...");
                    Console.Write("Enter Doctor ID: ");
                    if (int.TryParse(Console.ReadLine(), out int deleteId))
                    {
                        doctorService.DeleteDoctor(deleteId);
                    }
                    else
                    {
                        Console.WriteLine("Invalid ID. Press any key to continue...");
                        Console.ReadKey();
                        return;
                    }

                    break;
                case 0:
                    return; // Go back to main menu
                default:
                    Console.WriteLine("Invalid choice. Press any key to continue...");
                    Console.ReadLine();
                    break;
            }
        }

        static void ManagePatientsMenu(AppDbContext context)
        {
            Console.Clear();
            Console.WriteLine("--- Manage Patients ---");
            Console.WriteLine("1. Add Patient");
            Console.WriteLine("2. View All Patients");
            Console.WriteLine("3. Update Patient");
            Console.WriteLine("4. Delete Patient");
            Console.WriteLine("5. Find Patient by ID");
            Console.WriteLine("0. Back");
            Console.Write("Enter your choice: ");
            int.TryParse(Console.ReadLine(), out int choice);
            PatientService patientService = new PatientService(context);
            switch (choice)
            {
                case 1:
                    Console.WriteLine("Adding New Patient...");
                    Console.Write("Enter Patient FName: ");
                    string Fname = Console.ReadLine()!;
                    Console.Write("Enter Patient LName: ");
                    string Lname = Console.ReadLine()!;
                    FullName name = new FullName { FirstName = Fname, LastName = Lname };
                    Console.Write("Enter Gender: ");
                    string gender = Console.ReadLine()!;
                    Console.Write("Enter Date of Birth (yyyy-MM-dd): ");
                    if (DateTime.TryParse(Console.ReadLine(), out DateTime dob))
                    {
                        Console.Write("Enter Phone Number: ");
                        string phoneNumber = Console.ReadLine()!;
                        Console.Write("Enter Address: ");
                        string address = Console.ReadLine()!;
                        patientService.AddPatient(name, gender, dob, phoneNumber, address);
                    }
                    else
                    {
                        Console.WriteLine("Invalid Date of Birth. Press any key to continue...");
                        Console.ReadKey();
                    }
                    break;
                case 2:
                    Console.WriteLine("Viewing All Patients...");
                    patientService.ViewAllPatients();
                    break;
                case 3:
                    Console.WriteLine("Updating Patient...");
                    Console.Write("Enter Patient ID: ");
                    if (int.TryParse(Console.ReadLine(), out int id))
                    {
                            Console.Write("Enter New Phone Number: ");
                            string newPhoneNumber = Console.ReadLine()!;
                            patientService.UpdatePatient(id,newPhoneNumber);
                    }
                    else
                    {
                        Console.WriteLine("Invalid ID. Press any key to continue...");
                        Console.ReadKey();
                    }
                    break;
                case 4:
                    Console.WriteLine("Deleting Patient...");
                    Console.Write("Enter Patient ID: ");
                    if (int.TryParse(Console.ReadLine(), out int deleteId))
                    {
                        patientService.DeletePatient(deleteId);
                    }
                    else
                    {
                        Console.WriteLine("Invalid ID. Press any key to continue...");
                        Console.ReadKey();
                    }
                    break;
                case 5:
                    Console.WriteLine("Finding Patient by ID...");
                    Console.Write("Enter Patient ID: ");
                    if (int.TryParse(Console.ReadLine(), out int findId))
                    {
                        var patient = patientService.FindPatientById(findId);
                        Console.WriteLine(patient?.Name);
                    }
                    else
                    {
                        Console.WriteLine("Invalid ID. Press any key to continue...");
                        Console.ReadKey();
                    }
                    break;
                case 0:
                    return; // Go back to main menu  
                default:
                    Console.WriteLine("Invalid choice. Press any key to continue...");
                    Console.ReadKey();
                    break;
            }
        }

        static void ManageRoomsMenu(AppDbContext context)
        {
            Console.Clear();
            Console.WriteLine("--- Manage Rooms ---");
            Console.WriteLine("1. Add Room");
            Console.WriteLine("2. View All Rooms");
            Console.WriteLine("3. Update Room");
            Console.WriteLine("4. Delete Room");
            Console.WriteLine("0. Back");
            Console.Write("Enter your choice: ");
            int.TryParse(Console.ReadLine(), out int choice);
            RoomService roomService = new RoomService(context);
            switch (choice)
            {
                case 1:
                    Console.WriteLine("Adding New Room...");
                    Console.Write("Enter Room Number: ");
                    string roomNumber = Console.ReadLine()!;
                    Console.Write("Enter Room Type (e.g., Regular, ICU , VIP): ");
                    string roomTypeInput = Console.ReadLine()!;
                    if (Enum.TryParse(roomTypeInput, out RoomType roomType))
                    {
                        roomService.AddRoom(roomNumber, roomType);
                    }
                    else
                    {
                        Console.WriteLine("Invalid Room Type. Press any key to continue...");
                        Console.ReadKey();
                    }
                    break;
                case 2:
                    Console.WriteLine("Viewing All Rooms...");
                    roomService.ViewAllRooms();
                    break;
                case 3:
                    Console.WriteLine("Updating Room...");
                    Console.Write("Enter Room ID: ");
                    if (int.TryParse(Console.ReadLine(), out int roomId))
                    {
                        Console.Write("Enter New Room Number: ");
                        string newRoomNumber = Console.ReadLine()!;
                        Console.Write("Enter New Room Type (e.g., Single, Double): ");
                        string newRoomTypeInput = Console.ReadLine()!;
                        if (Enum.TryParse(newRoomTypeInput, out RoomType newRoomType))
                        {
                            roomService.UpdateRoom(roomId, newRoomNumber, newRoomType);
                        }
                        else
                        {
                            Console.WriteLine("Invalid Room Type. Press any key to continue...");
                            Console.ReadKey();
                        }
                    }
                    else
                    {
                        Console.WriteLine("Invalid Room ID. Press any key to continue...");
                        Console.ReadKey();
                    }
                    break;
                case 4:
                    Console.WriteLine("Deleting Room...");
                    Console.Write("Enter Room ID: ");
                    if (int.TryParse(Console.ReadLine(), out int deleteRoomId))
                    {
                        roomService.DeleteRoom(deleteRoomId);
                    }
                    else
                    {
                        Console.WriteLine("Invalid Room ID. Press any key to continue...");
                        Console.ReadKey();
                    }
                    break;
                case 0:
                    return; // Go back to main menu  
                default:
                    Console.WriteLine("Invalid choice. Press any key to continue...");
                    Console.ReadKey();
                    break;
            }
        }

        static void ManageAppointmentsMenu(AppDbContext context)
        {
            Console.Clear();
            Console.WriteLine("--- Manage Appointments ---");
            Console.WriteLine("1. Schedule Appointment");
            Console.WriteLine("2. View All Appointments");
            Console.WriteLine("3. Confirm/Cancel Appointment");
            Console.WriteLine("4. Delete Appointment");
            Console.WriteLine("0. Back");
            Console.Write("Enter your choice: ");
            int.TryParse(Console.ReadLine(), out int choice);
            AppointmentService appointmentService = new AppointmentService(context);
            switch (choice)
            {
                case 1:
                    Console.WriteLine("Scheduling New Appointment...");
                    Console.Write("Enter Patient ID: ");
                    if (int.TryParse(Console.ReadLine(), out int patientId))
                    {
                        Console.Write("Enter Doctor ID: ");
                        if (int.TryParse(Console.ReadLine(), out int doctorId))
                        {
                            Console.Write("Enter Appointment Date (yyyy-MM-dd): ");
                            if (DateTime.TryParse(Console.ReadLine(), out DateTime appointmentDate))
                            {
                                Console.Write("Enter Appointment Time (HH:mm): ");
                                if (TimeSpan.TryParse(Console.ReadLine(), out TimeSpan appointmentTime))
                                {
                                    appointmentService.AddAppointment(patientId, doctorId, appointmentDate, appointmentTime, Status.Scheduled);
                                }
                                else
                                {
                                    Console.WriteLine("Invalid Appointment Time. Press any key to continue...");
                                    Console.ReadKey();
                                }
                            }
                            else
                            {
                                Console.WriteLine("Invalid Appointment Date. Press any key to continue...");
                                Console.ReadKey();
                            }
                        }
                        else
                        {
                            Console.WriteLine("Invalid Doctor ID. Press any key to continue...");
                            Console.ReadKey();
                        }
                    }
                    else
                    {
                        Console.WriteLine("Invalid Patient ID. Press any key to continue...");
                        Console.ReadKey();
                    }
                    break;
                case 2:
                    Console.WriteLine("Viewing All Appointments...");
                    appointmentService.ViewAllAppointments();
                    break;
                case 3:
                    Console.WriteLine("Confirming/Canceling Appointment...");
                    Console.Write("Enter Appointment ID: ");
                    if (int.TryParse(Console.ReadLine(), out int id))
                    {
                        Console.Write("Enter New Status (Confirmed/Cancelled): ");
                        string statusInput = Console.ReadLine()!;
                        if (Enum.TryParse(statusInput, true, out Status status))
                        {
                            appointmentService.ChangeStatus(id, status);
                        }
                        else
                        {
                            Console.WriteLine("Invalid Status. Press any key to continue...");
                            Console.ReadKey();
                        }
                    }
                    else
                    {
                        Console.WriteLine("Invalid Appointment ID. Press any key to continue...");
                        Console.ReadKey();
                    }
                        break;
                case 4:
                    Console.WriteLine("Deleting Appointment...");
                    Console.Write("Enter Appointment ID: ");
                    if (int.TryParse(Console.ReadLine(), out int deleteAppointmentId))
                    {
                        appointmentService.DeleteAppointment(deleteAppointmentId);
                    }
                    else
                    {
                        Console.WriteLine("Invalid Appointment ID. Press any key to continue...");
                        Console.ReadKey();
                    }
                    break;
                case 0:
                    return; // Go back to main menu  
                default:
                    Console.WriteLine("Invalid choice. Press any key to continue...");
                    Console.ReadKey();
                    break;
            }

        }

        static void ManageAdmissionsMenu(AppDbContext context)
        {
            Console.Clear();
            Console.WriteLine("--- Manage Admissions ---");
            Console.WriteLine("1. Admit Patient");
            Console.WriteLine("0. Back");
            Console.Write("Enter your choice: ");
            int.TryParse(Console.ReadLine(), out int choice);
            AdmissionService admissionService = new AdmissionService(context);
            switch (choice)
            {
                case 1:
                    Console.WriteLine("Admitting New Patient...");
                    Console.Write("Enter Doctor ID: ");
                    if (int.TryParse(Console.ReadLine(), out int doctorId))
                    {
                        Console.Write("Enter Patient ID: ");
                        if (int.TryParse(Console.ReadLine(), out int patientId))
                        {
                            Console.Write("Enter Admission Date (yyyy-MM-dd): ");
                            if (DateTime.TryParse(Console.ReadLine(), out DateTime admissionDate))
                            {
                                Console.Write("Enter Discharge Date (yyyy-MM-dd): ");
                                if (DateTime.TryParse(Console.ReadLine(), out DateTime dischargeDate))
                                {
                                    admissionService.AdmitPatient(doctorId, patientId, admissionDate, dischargeDate);
                                }
                                else
                                {
                                    Console.WriteLine("Invalid Discharge Date. Press any key to continue...");
                                    Console.ReadKey();
                                }
                            }
                            else
                            {
                                Console.WriteLine("Invalid Admission Date. Press any key to continue...");
                                Console.ReadKey();
                            }
                        }
                        else
                        {
                            Console.WriteLine("Invalid Patient ID. Press any key to continue...");
                            Console.ReadKey();
                        }
                    }
                    else
                    {
                        Console.WriteLine("Invalid Doctor ID. Press any key to continue...");
                        Console.ReadKey();
                    }
                    break;
                case 0:
                    return; // Go back to main menu  
                default:
                    Console.WriteLine("Invalid choice. Press any key to continue...");
                    Console.ReadKey();
                    break;
            }
        }

        static void ManagePrescriptionsMenu(AppDbContext context)
        {
            Console.Clear();
            Console.WriteLine("--- Manage Prescriptions ---");
            Console.WriteLine("1. Add Prescription");
            Console.WriteLine("2. View Prescriptions for Appointment");
            Console.WriteLine("0. Back");
            Console.Write("Enter your choice: ");
            int.TryParse(Console.ReadLine(), out int choice);
            PrescriptionService perscriptionService = new PrescriptionService(context);
            switch (choice)
            {
                case 1:
                    Console.WriteLine("Adding New Prescription...");
                    Console.Write("Enter Medication: ");
                    string medication = Console.ReadLine()!;
                    Console.Write("Enter Dosage: ");
                    string dosage = Console.ReadLine()!;
                    Console.Write("Enter Appointment ID: ");
                    if (int.TryParse(Console.ReadLine(), out int appointmentId))
                    {
                        Console.Write("Enter Notes (optional): ");
                        string? notes = Console.ReadLine();
                        perscriptionService.AddPrescription(medication, dosage, appointmentId, notes);
                    }
                    else
                    {
                        Console.WriteLine("Invalid Appointment ID. Press any key to continue...");
                        Console.ReadKey();
                    }
                    break;
                case 2:
                    Console.WriteLine("Viewing Prescriptions for Appointments...");
                    perscriptionService.ViewPrescriptionsPerAppointment();
                    break;
                case 0:
                    return; // Go back to main menu  
                default:
                    Console.WriteLine("Invalid choice. Press any key to continue...");
                    Console.ReadKey();
                    break;
            }

        }
    }
}
