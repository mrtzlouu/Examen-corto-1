class UNICAES {
    //Comentarios agregados por mi para no perderme en el código, ya que es muy largo y no quiero perderme en el proceso de desarrollo del mismo.
    //(el codigo NO esta hecho con IA)

    //_______________________________________________________________________________________
    //VARIABLES GLOBALES
    //_______________________________________________________________________________________
    static int cantidaddeactividades;
    static string[] carnet = new string[750];
    static string[] nombre = new string[750];
    static int[] edadEst = new int[750];
    static int[] facultadEst = new int[750];
    static int[] carreraEst = new int[750];
    static double[,,] notas = new double[750, 3, 3];
    static int[] clasesTotalesArr = new int[750];
    static int[] clasesAsistidasArr = new int[750];
    static double[] porcentajeAsistenciaArr = new double[750];

    static int totalEstudiantes = 0;
    static int[,] contadorPorCarrera = new int[5, 3];


    //_______________________________________________________________________________________
    //MAIN (NO TOCAAR)
    //_______________________________________________________________________________________

    static void Main(string[] args)
    {
        int opcion;
        do
        {
            Console.Clear();
            Console.WriteLine(". . . BIENVENIDO AL SISTEMA DE GESTIÓN DE ESTUDIANTES . . .");
            Console.WriteLine("¿Qué es lo que desea hacer?");
            Console.WriteLine("1. Registrar un estudiante.");
            Console.WriteLine("2. Ingresar notas de un estudiante.");
            Console.WriteLine("3. Editar notas de un estudiante.");
            Console.WriteLine("4. Ingresar asistencia de un estudiante.");
            Console.WriteLine("5. Mostrar estudiantes.");
            Console.WriteLine("6. Buscar un estudiante.");
            Console.WriteLine("7. Mostrar estadisticas.");
            Console.WriteLine("8. Mostrar ranking de alumnos.");
            Console.WriteLine("9. Salir del programa.");
            Console.Write("Seleccione una opción: ");

            opcion = LeerEntero("");

            switch (opcion)
            {
                case 1:
                    RegistrarEstudiante();
                    break;
                case 2:
                    RegistrarNotas();
                    break;
                case 3:
                    EditarNotas();
                    break;
                case 4:
                    RegistrarAsistencia();
                    break;
                case 5:
                    MostrarEstudiantes();
                    break;
                case 6:
                    BuscarEstudiante();
                    break;
                case 7:
                    MostrarEstadisticas();
                    break;
                case 8:
                    MostrarRanking();
                    break;
                default:
                    if (opcion == 9)
                    {
                        Console.WriteLine("Cerrando Programa, tenga un buen día. (Presione cualquier tecla para continuar)");
                        Console.ReadKey();
                    }
                    else
                    {
                        Console.WriteLine("Opción inválida.");
                        Console.ReadKey();
                    }
                    break;
            }
        } while (opcion != 9);
    }

    //_______________________________________________________________________________________
    //FUNCIONES PRINCIPALES
    //_______________________________________________________________________________________
    static void RegistrarEstudiante()
    {
        int facultad;
        int carrera;
        string continuar;

        do
        {
            facultad = SeleccionarFacultad();
            if (facultad == 0)
                return;

            switch (facultad)
            {
                case 1:
                    carrera = FacultadHumanidades();
                    break;
                case 2:
                    carrera = FacultadCiencias();
                    break;
                case 3:
                    carrera = FacultadIngenieria();
                    break;
                case 4:
                    carrera = FacultadMedicina();
                    break;
                default:
                    carrera = Maestrias();
                    break;
            }

            if (carrera == 0)
                continue;

            do
            {
                if (contadorPorCarrera[facultad - 1, carrera - 1] >= 50)
                {
                    Console.WriteLine("Ya se alcanzó el máximo de 50 estudiantes en esta carrera.");
                    break;
                }

                string nombreEstudiante = LeerTexto("Ingrese el nombre del estudiante: ");
                string carnetEstudiante = LeerCarnet("Ingrese el carnet del estudiante: ");
                int edadEstudiante = LeerEdad("Ingrese la edad del estudiante: ");

                carnet[totalEstudiantes] = carnetEstudiante;
                nombre[totalEstudiantes] = nombreEstudiante;
                edadEst[totalEstudiantes] = edadEstudiante;
                facultadEst[totalEstudiantes] = facultad;
                carreraEst[totalEstudiantes] = carrera;

                totalEstudiantes++;
                contadorPorCarrera[facultad - 1, carrera - 1]++;

                Console.WriteLine("Estudiante registrado con éxito.");
                Console.WriteLine("¿Desea registrar otro estudiante en esta misma carrera? (SI/NO)");
                continuar = LeerTexto("Respuesta: ").ToUpper();

            } while (continuar == "SI");

        } while (true);
    }
    static void RegistrarNotas()
    {
        int facultad;
        int carrera;
        int estudiante;

        facultad = SeleccionarFacultad();
        if (facultad == 0)
            return;

        switch (facultad)
        {
            case 1:
                carrera = FacultadHumanidades();
                break;
            case 2:
                carrera = FacultadCiencias();
                break;
            case 3:
                carrera = FacultadIngenieria();
                break;
            case 4:
                carrera = FacultadMedicina();
                break;
            default:
                carrera = Maestrias();
                break;
        }

        if (carrera == 0)
            return;

        estudiante = SeleccionarEstudiante(facultad, carrera);
        if (estudiante == -1)
            return;

        Console.Clear();
        Console.WriteLine("Estudiante seleccionado: " + nombre[estudiante]);

        for (int materia = 0; materia < 3; materia++)
        {
            Console.WriteLine(". . . MATERIA " + (materia + 1) + " . . .");

            for (int periodo = 0; periodo < 3; periodo++)
            {
                Console.WriteLine("Periodo " + (periodo + 1) + ":");
                notas[estudiante, materia, periodo] = RegistarNotas();
            }

            double promedioFinal = PromedioMateria(estudiante, materia);
            Console.WriteLine("Promedio final de la materia " + (materia + 1) + ": " + promedioFinal);

            if (promedioFinal >= 6.0)
                Console.WriteLine("El alumno APROBÓ la materia.");
            else
                Console.WriteLine("El alumno REPROBÓ la materia.");
        }

        Console.WriteLine("Presione cualquier tecla para continuar.");
        Console.ReadKey();
    }

    static void EditarNotas()
    {
        int facultad;
        int carrera;
        int estudiante;
        int materia;
        int periodo;

        facultad = SeleccionarFacultad();
        if (facultad == 0)
            return;

        switch (facultad)
        {
            case 1:
                carrera = FacultadHumanidades();
                break;
            case 2:
                carrera = FacultadCiencias();
                break;
            case 3:
                carrera = FacultadIngenieria();
                break;
            case 4:
                carrera = FacultadMedicina();
                break;
            default:
                carrera = Maestrias();
                break;
        }

        if (carrera == 0)
            return;

        estudiante = SeleccionarEstudiante(facultad, carrera);
        if (estudiante == -1)
            return;

        Console.Clear();
        Console.WriteLine("Estudiante seleccionado: " + nombre[estudiante]);

        do
        {
            Console.WriteLine("¿Qué materia desea editar?");
            Console.WriteLine("1. Materia 1.");
            Console.WriteLine("2. Materia 2.");
            Console.WriteLine("3. Materia 3.");
            Console.Write("Seleccione una opción: ");
            materia = LeerEntero("");

            if (materia < 1 || materia > 3)
                Console.WriteLine("Opción inválida.");

        } while (materia < 1 || materia > 3);

        do
        {
            Console.WriteLine(". . . NOTAS ACTUALES DE LA MATERIA " + materia + " . . .");
            Console.WriteLine("1. Periodo 1. Nota actual: " + notas[estudiante, materia - 1, 0]);
            Console.WriteLine("2. Periodo 2. Nota actual: " + notas[estudiante, materia - 1, 1]);
            Console.WriteLine("3. Periodo 3. Nota actual: " + notas[estudiante, materia - 1, 2]);
            Console.Write("Seleccione el periodo a editar: ");
            periodo = LeerEntero("");

            if (periodo < 1 || periodo > 3)
                Console.WriteLine("Opción inválida.");

        } while (periodo < 1 || periodo > 3);

        Console.WriteLine("Ingresando la nueva nota para el periodo " + periodo + ":");
        notas[estudiante, materia - 1, periodo - 1] = RegistarNotas();

        double promedioFinal = PromedioMateria(estudiante, materia - 1);
        Console.WriteLine("Nuevo promedio final de la materia: " + promedioFinal);

        if (promedioFinal >= 6.0)
            Console.WriteLine("El alumno APROBÓ la materia.");
        else
            Console.WriteLine("El alumno REPROBÓ la materia.");

        Console.WriteLine("Presione cualquier tecla para continuar.");
        Console.ReadKey();
    }
    static void RegistrarAsistencia()
    {
     
    }

    static void MostrarEstudiantes()
    {

    }

    static void BuscarEstudiante()
    {

    }

    static void MostrarEstadisticas()
    {

    }

    static void MostrarRanking()
    {

    }


    //_______________________________________________________________________________________
    //VALIDACIONES 
    //_______________________________________________________________________________________

    //1. Función para leer texto desde la consola con validación.
    static string LeerTexto(string mensaje)
    {
        string valor;
        do
        {
            Console.Write(mensaje);
            valor = Console.ReadLine() ?? "";

            if (string.IsNullOrWhiteSpace(valor))
            {
                Console.WriteLine("No puede quedar vacío. Intente de nuevo.");
                valor = "";
            }
            else if (!System.Text.RegularExpressions.Regex.IsMatch(valor, @"^[\p{L}\p{N} ]+$"))
            {
                Console.WriteLine("No se permiten caracteres especiales. Intente de nuevo.");
                valor = "";
            }

        } while (string.IsNullOrWhiteSpace(valor));

        return ValidarMayusculasMinusculas(valor);
    }

    //2. Función para validar mayúsculas y minúsculas en un texto
    static string ValidarMayusculasMinusculas(string input)
    {
        if (string.IsNullOrEmpty(input))
            return input;

        string[] palabras = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);

        for (int i = 0; i < palabras.Length; i++)
        {
            palabras[i] = char.ToUpper(palabras[i][0]) + palabras[i].Substring(1).ToLower();
        }

        return string.Join(" ", palabras);
    }

    //3. Función para leer un número entero desde la consola con validación
    static int LeerEntero(string mensaje)
    {
        int valor;
        string input;
        bool valido;
        do
        {
            if (mensaje != "")
                Console.Write(mensaje);

            input = Console.ReadLine() ?? "";
            valido = int.TryParse(input, out valor) && valor >= 0;

            if (!valido)
                Console.WriteLine("Ingrese un número entero válido. Intente de nuevo.");
        } while (!valido);
        return valor;
    }

    //4. Función para leer y validar una nota (debe estar entre 0 y 10)
    static double LeerNota(string mensaje)
    {
        double nota;
        do
        {
            nota = LeerDouble(mensaje);

            if (nota < 0 || nota > 10)
                Console.WriteLine("La nota debe estar entre 0 y 10. Intente de nuevo.");

        } while (nota < 0 || nota > 10);

        return nota;
    }

    static double LeerDouble(string mensaje)
    {
        double valor;
        string input;
        bool valido;
        do
        {
            if (mensaje != "")
                Console.Write(mensaje);

            input = Console.ReadLine() ?? "";
            valido = double.TryParse(input, out valor) && valor >= 0;

            if (!valido)
                Console.WriteLine("Ingrese un número válido. Intente de nuevo.");
        } while (!valido);
        return valor;
    }

    //5. Función para leer y validar el carnet (letras, números y guiones, sin duplicados)
    static string LeerCarnet(string mensaje)
    {
        string valor;
        bool valido;
        do
        {
            Console.Write(mensaje);
            valor = Console.ReadLine() ?? "";

            if (string.IsNullOrWhiteSpace(valor))
            {
                Console.WriteLine("El carnet no puede quedar vacío. Intente de nuevo.");
                valido = false;
            }
            else if (!System.Text.RegularExpressions.Regex.IsMatch(valor, @"^[A-Za-z0-9-]+$"))
            {
                Console.WriteLine("El carnet solo puede contener letras, números y guiones. Intente de nuevo.");
                valido = false;
            }
            else if (CarnetExiste(valor))
            {
                Console.WriteLine("Ese carnet ya está registrado. Intente de nuevo.");
                valido = false;
            }
            else
            {
                valido = true;
            }

        } while (!valido);

        return valor;
    }

    static bool CarnetExiste(string carnetBuscado)
    {
        for (int i = 0; i < totalEstudiantes; i++)
        {
            if (carnet[i] == carnetBuscado)
                return true;
        }
        return false;
    }

    //6. Función para leer y validar la edad (mayor a 15 y menor a 50)
    static int LeerEdad(string mensaje)
    {
        int edad;
        do
        {
            edad = LeerEntero(mensaje);

            if (edad <= 15 || edad >= 50)
                Console.WriteLine("La edad debe ser mayor a 15 y menor a 50. Intente de nuevo.");

        } while (edad <= 15 || edad >= 50);

        return edad;
    }

    //_______________________________________________________________________________________
    //FUNCIONES SECUNDARIAS UTILIDADES DE NEGOCIO
    //_______________________________________________________________________________________

    //1. Función para listar los estudiantes de una carrera y seleccionar uno, devuelve el índice global del estudiante o -1
    static int SeleccionarEstudiante(int facultad, int carrera)
    {
        int[] indices = new int[50];
        int cantidad = 0;

        for (int i = 0; i < totalEstudiantes; i++)
        {
            if (facultadEst[i] == facultad && carreraEst[i] == carrera)
            {
                indices[cantidad] = i;
                cantidad++;
            }
        }

        if (cantidad == 0)
        {
            Console.WriteLine("No hay estudiantes registrados en esta carrera.");
            Console.ReadKey();
            return -1;
        }

        int opcion;
        do
        {
            Console.Clear();
            Console.WriteLine(". . . LISTADO DE ESTUDIANTES . . .");
            for (int i = 0; i < cantidad; i++)
                Console.WriteLine((i + 1) + ". " + nombre[indices[i]] + " - Carnet: " + carnet[indices[i]]);
            Console.WriteLine((cantidad + 1) + ". Regresar.");
            Console.Write("Seleccione un estudiante: ");
            opcion = LeerEntero("");

            if (opcion < 1 || opcion > cantidad + 1)
                Console.WriteLine("Opción inválida.");

        } while (opcion < 1 || opcion > cantidad + 1);

        if (opcion == cantidad + 1)
            return -1;

        return indices[opcion - 1];
    }

    //2. Funcion para la division del 100% en notas (50% actividades (permitidas hasta 5) y 50% examen parcial)
    static double RegistarNotas()
    {

        do
        {
            Console.WriteLine("Ingrese la cantidad de actividades (máximo 5):");
            cantidaddeactividades = LeerEntero("");

            if (cantidaddeactividades == 0)
            {
                Console.WriteLine("La cantidad de actividades debe de ser mayor a 0.");
            }
            else if (cantidaddeactividades > 5)
            {
                Console.WriteLine("La cantidad de actividades no puede ser mayor a 5. Intente de nuevo.");
            }
            else
            {
                Console.WriteLine("Usted ingresó " + cantidaddeactividades + " actividades.");
            }

        } while (cantidaddeactividades == 0 || cantidaddeactividades > 5);

        return calcularPromedioPeriodo();
    }

    //3. Función para calcular el promedio del periodo
    static double calcularPromedioPeriodo()
    {
        double sumaNotas = 0;
        double promedioActividades;

        for (int i = 0; i < cantidaddeactividades; i++)
        {
            Console.WriteLine("Ingrese la nota de la actividad " + (i + 1) + ":");
            double nota = LeerNota("");
            sumaNotas += nota;
        }

        promedioActividades = sumaNotas / cantidaddeactividades;

        Console.WriteLine("Ingrese la nota del examen parcial:");
        double notaParcial = LeerNota("");

        double promedioPeriodo = (promedioActividades * 0.5) + (notaParcial * 0.5);
        Console.WriteLine("El promedio del periodo es: " + promedioPeriodo);
        return promedioPeriodo;
    }

    //4. Función para calcular el promedio final de una materia a partir de sus 3 periodos
    static double PromedioMateria(int estudiante, int materia)
    {
        double suma = 0;
        for (int periodo = 0; periodo < 3; periodo++)
            suma += notas[estudiante, materia, periodo];

        return Math.Round(suma / 3, 2);
    }

    //_______________________________________________________________________________________
    //MENU DE FACULTADES Y CARRERAS
    //_______________________________________________________________________________________

    //1. Función para seleccionar la facultad, devuelve el número de facultad (1-5) o 0 si desea regresar
    static int SeleccionarFacultad()
    {
        int opcion;
        do
        {
            Console.Clear();
            Console.WriteLine(". . . SELECCIONE LA FACULTAD . . .");
            Console.WriteLine("1. Facultad de Ciencias Humanisticas.");
            Console.WriteLine("2. Facultad de Ciencias Empresariales.");
            Console.WriteLine("3. Facultad de Ingeniería y Arquitectura.");
            Console.WriteLine("4. Facultad de Ciencias de la Salud.");
            Console.WriteLine("5. Maestrías.");
            Console.WriteLine("6. Regresar al menú principal.");
            Console.Write("Seleccione una opción: ");
            opcion = LeerEntero("");

            if (opcion < 1 || opcion > 6)
                Console.WriteLine("Opción inválida.");

        } while (opcion < 1 || opcion > 6);

        if (opcion == 6)
            return 0;

        return opcion;
    }

    //2. Función para la facultad de Ciencias Humanisticas, devuelve la carrera (1-3) o 0 si desea regresar
    static int FacultadHumanidades()
    {
        int opcion;
        do
        {
            Console.Clear();
            Console.WriteLine(". . . BIENVENIDO A LA FACULTAD DE CIENCIAS HUMANISTICAS . . .");
            Console.WriteLine("Listado de Carreras:");
            Console.WriteLine("1. Licenciatura en comunicaciones y periodismo.");
            Console.WriteLine("2. Licenciatura en diseño Gráfico.");
            Console.WriteLine("3. Licenciatura en idioma inglés.");
            Console.WriteLine("4. Regresar al menú de facultades.");
            Console.Write("Seleccione una opción: ");
            opcion = LeerEntero("");

            if (opcion < 1 || opcion > 4)
                Console.WriteLine("Opción inválida.");

        } while (opcion < 1 || opcion > 4);

        if (opcion == 4)
            return 0;

        return opcion;
    }

    //3. Función para la facultad de Ciencias Empresariales, devuelve la carrera (1-3) o 0 si desea regresar
    static int FacultadCiencias()
    {
        int opcion;
        do
        {
            Console.Clear();
            Console.WriteLine(". . . BIENVENIDO A LA FACULTAD DE CIENCIAS EMPRESARIALES . . .");
            Console.WriteLine("Listado de Carreras:");
            Console.WriteLine("1. Licenciatura en contaduría pública.");
            Console.WriteLine("2. Licenciatura en Administración de empresas.");
            Console.WriteLine("3. Licenciatura en ciencias juridicas.");
            Console.WriteLine("4. Regresar al menú de facultades.");
            Console.Write("Seleccione una opción: ");
            opcion = LeerEntero("");

            if (opcion < 1 || opcion > 4)
                Console.WriteLine("Opción inválida.");

        } while (opcion < 1 || opcion > 4);

        if (opcion == 4)
            return 0;

        return opcion;
    }

    //4. Función para la facultad de Ingeniería y Arquitectura, devuelve la carrera (1-3) o 0 si desea regresar
    static int FacultadIngenieria()
    {
        int opcion;
        do
        {
            Console.Clear();
            Console.WriteLine(". . . BIENVENIDO A LA FACULTAD DE INGENIERÍA Y ARQUITECTURA . . .");
            Console.WriteLine("Listado de Carreras:");
            Console.WriteLine("1. Ingeniería Civil.");
            Console.WriteLine("2. Ingeniería en desarrollo de software.");
            Console.WriteLine("3. Arquitectura.");
            Console.WriteLine("4. Regresar al menú de facultades.");
            Console.Write("Seleccione una opción: ");
            opcion = LeerEntero("");

            if (opcion < 1 || opcion > 4)
                Console.WriteLine("Opción inválida.");

        } while (opcion < 1 || opcion > 4);

        if (opcion == 4)
            return 0;

        return opcion;
    }

    //5. Función para la facultad de Ciencias de la Salud, devuelve la carrera (1-3) o 0 si desea regresar
    static int FacultadMedicina()
    {
        int opcion;
        do
        {
            Console.Clear();
            Console.WriteLine(". . . BIENVENIDO A LA FACULTAD DE CIENCIAS DE LA SALUD . . .");
            Console.WriteLine("Listado de Carreras:");
            Console.WriteLine("1. Doctorado en Medicina.");
            Console.WriteLine("2. Licenciatura en Enfermería.");
            Console.WriteLine("3. Licenciatura en Química y Farmacia.");
            Console.WriteLine("4. Regresar al menú de facultades.");
            Console.Write("Seleccione una opción: ");
            opcion = LeerEntero("");

            if (opcion < 1 || opcion > 4)
                Console.WriteLine("Opción inválida.");

        } while (opcion < 1 || opcion > 4);

        if (opcion == 4)
            return 0;

        return opcion;
    }

    //6. Función para las Maestrías, devuelve la carrera (1-3) o 0 si desea regresar
    static int Maestrias()
    {
        int opcion;
        do
        {
            Console.Clear();
            Console.WriteLine(". . . BIENVENIDO A LAS MAESTRÍAS . . .");
            Console.WriteLine("Listado de Maestrías:");
            Console.WriteLine("1. Maestría en Educación.");
            Console.WriteLine("2. Maestría en Administración de Empresas.");
            Console.WriteLine("3. Maestría en Ingeniería.");
            Console.WriteLine("4. Regresar al menú de facultades.");
            Console.Write("Seleccione una opción: ");
            opcion = LeerEntero("");

            if (opcion < 1 || opcion > 4)
                Console.WriteLine("Opción inválida.");

        } while (opcion < 1 || opcion > 4);

        if (opcion == 4)
            return 0;

        return opcion;
    }
}


