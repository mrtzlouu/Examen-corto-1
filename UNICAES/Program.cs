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
            Console.WriteLine("9. Eliminar un estudiante.");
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
                case 9:
                    EliminarEstudiante();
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

    //1. Función para registrar un estudiante, seleccionando facultad y carrera, y validando que no se exceda el máximo de 50 estudiantes por carrera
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

    //2. Función para registrar notas de un estudiante, seleccionando facultad, carrera y estudiante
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

    //3. Función para editar notas de un estudiante, seleccionando facultad, carrera, estudiante, materia y periodo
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

    //4. Función para registrar asistencia de un estudiante, seleccionando facultad, carrera y estudiante
    static void RegistrarAsistencia()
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

        int sumaClasesTotales = 0;
        int sumaClasesAsistidas = 0;

        for (int periodo = 1; periodo <= 3; periodo++)
        {
            Console.WriteLine(". . . PERIODO " + periodo + " . . .");

            int clasesTotales;
            do
            {
                clasesTotales = LeerEntero("Ingrese la cantidad de clases impartidas: ");
                if (clasesTotales <= 0)
                    Console.WriteLine("La cantidad de clases debe ser mayor a 0. Intente de nuevo.");

            } while (clasesTotales <= 0);

            int clasesAsistidas = LeerClasesAsistidas("Ingrese la cantidad de clases asistidas: ", clasesTotales);

            sumaClasesTotales += clasesTotales;
            sumaClasesAsistidas += clasesAsistidas;
        }

        clasesTotalesArr[estudiante] = sumaClasesTotales;
        clasesAsistidasArr[estudiante] = sumaClasesAsistidas;
        porcentajeAsistenciaArr[estudiante] = Math.Round((double)sumaClasesAsistidas / sumaClasesTotales * 100, 2);

        Console.WriteLine("Porcentaje de asistencia: " + porcentajeAsistenciaArr[estudiante] + "%");

        if (porcentajeAsistenciaArr[estudiante] >= 75)
            Console.WriteLine("El alumno cumple con la asistencia mínima.");
        else
            Console.WriteLine("El alumno NO cumple con la asistencia mínima.");

        Console.WriteLine("Presione cualquier tecla para continuar.");
        Console.ReadKey();
    }

    //5. Función para mostrar estudiantes de una facultad y carrera, mostrando sus datos y promedio final de cada materia
    static void MostrarEstudiantes()
    {
        int facultad;
        int carrera;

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

        Console.Clear();
        Console.WriteLine(". . . LISTADO DE ESTUDIANTES . . .");

        bool hayEstudiantes = false;

        for (int i = 0; i < totalEstudiantes; i++)
        {
            if (facultadEst[i] == facultad && carreraEst[i] == carrera)
            {
                hayEstudiantes = true;

                Console.WriteLine("Nombre: " + nombre[i]);
                Console.WriteLine("Carnet: " + carnet[i]);
                Console.WriteLine("Edad: " + edadEst[i]);

                for (int materia = 0; materia < 3; materia++)
                    Console.WriteLine("Promedio Materia " + (materia + 1) + ": " + PromedioMateria(i, materia));

                if (clasesTotalesArr[i] == 0)
                    Console.WriteLine("Asistencia: No registrada.");
                else
                    Console.WriteLine("Asistencia: " + porcentajeAsistenciaArr[i] + "%");

                Console.WriteLine(". . . . . . . . . . . . . . . . . . . . . .");
            }
        }

        if (!hayEstudiantes)
            Console.WriteLine("No hay estudiantes registrados en esta carrera.");

        Console.WriteLine("Presione cualquier tecla para continuar.");
        Console.ReadKey();
    }

    //6. Función para buscar un estudiante por su carnet, mostrando sus datos y promedio final de cada materia
    static void BuscarEstudiante()
    {
        Console.Clear();
        Console.Write("Ingrese el carnet del estudiante a buscar: ");
        string carnetBuscado = Console.ReadLine() ?? "";

        int indice = -1;
        for (int i = 0; i < totalEstudiantes; i++)
        {
            if (carnet[i] == carnetBuscado)
            {
                indice = i;
                break;
            }
        }

        if (indice == -1)
        {
            Console.WriteLine("No se encontró ningún estudiante con ese carnet.");
        }
        else
        {
            Console.WriteLine(". . . ESTUDIANTE ENCONTRADO . . .");
            Console.WriteLine("Nombre: " + nombre[indice]);
            Console.WriteLine("Carnet: " + carnet[indice]);
            Console.WriteLine("Edad: " + edadEst[indice]);
            Console.WriteLine("Facultad: " + NombreFacultad(facultadEst[indice]));
            Console.WriteLine("Carrera: " + NombreCarrera(facultadEst[indice], carreraEst[indice]));

            for (int materia = 0; materia < 3; materia++)
                Console.WriteLine("Promedio Materia " + (materia + 1) + ": " + PromedioMateria(indice, materia));

            if (clasesTotalesArr[indice] == 0)
                Console.WriteLine("Asistencia: No registrada.");
            else
                Console.WriteLine("Asistencia: " + porcentajeAsistenciaArr[indice] + "%");
        }

        Console.WriteLine("Presione cualquier tecla para continuar.");
        Console.ReadKey();
    }

    //7. Función para mostrar estadísticas de estudiantes por facultad y carrera, incluyendo cantidad de estudiantes, promedio general y porcentaje de asistencia
    static void MostrarEstadisticas()
    {
        Console.Clear();
        Console.WriteLine(". . . ESTADÍSTICAS GENERALES . . .");

        if (totalEstudiantes == 0)
        {
            Console.WriteLine("No hay estudiantes registrados todavía.");
            Console.WriteLine("Presione cualquier tecla para continuar.");
            Console.ReadKey();
            return;
        }

        double sumaNotasUniversidad = 0;
        int cantidadNotasUniversidad = 0;

        int aprobadosNotaUniversidad = 0;
        int reprobadosNotaUniversidad = 0;

        int aprobadosAsistenciaUniversidad = 0;
        int reprobadosAsistenciaUniversidad = 0;
        int totalConAsistencia = 0;

        for (int i = 0; i < totalEstudiantes; i++)
        {
            double sumaMateriasEstudiante = 0;

            for (int materia = 0; materia < 3; materia++)
            {
                double promedioMateria = PromedioMateria(i, materia);
                sumaNotasUniversidad += promedioMateria;
                cantidadNotasUniversidad++;
                sumaMateriasEstudiante += promedioMateria;
            }

            double promedioEstudiante = Math.Round(sumaMateriasEstudiante / 3, 2);

            if (promedioEstudiante >= 6.0)
                aprobadosNotaUniversidad++;
            else
                reprobadosNotaUniversidad++;

            if (clasesTotalesArr[i] > 0)
            {
                totalConAsistencia++;
                if (porcentajeAsistenciaArr[i] >= 75)
                    aprobadosAsistenciaUniversidad++;
                else
                    reprobadosAsistenciaUniversidad++;
            }
        }

        double promedioGeneralUniversidad = Math.Round(sumaNotasUniversidad / cantidadNotasUniversidad, 2);

        Console.WriteLine("Promedio general de la universidad: " + promedioGeneralUniversidad);
        Console.WriteLine(". . . . . . . . . . . . . . . . . . . . . .");
        Console.WriteLine("Aprobados por nota: " + aprobadosNotaUniversidad + " (" + Math.Round((double)aprobadosNotaUniversidad / totalEstudiantes * 100, 2) + "%)");
        Console.WriteLine("Reprobados por nota: " + reprobadosNotaUniversidad + " (" + Math.Round((double)reprobadosNotaUniversidad / totalEstudiantes * 100, 2) + "%)");

        if (totalConAsistencia == 0)
        {
            Console.WriteLine("Asistencia: No hay asistencia registrada todavía.");
        }
        else
        {
            Console.WriteLine("Aprobados por asistencia: " + aprobadosAsistenciaUniversidad + " (" + Math.Round((double)aprobadosAsistenciaUniversidad / totalConAsistencia * 100, 2) + "%)");
            Console.WriteLine("Reprobados por asistencia: " + reprobadosAsistenciaUniversidad + " (" + Math.Round((double)reprobadosAsistenciaUniversidad / totalConAsistencia * 100, 2) + "%)");
        }

        Console.WriteLine(". . . . . . . . . . . . . . . . . . . . . .");
        Console.WriteLine("Presione cualquier tecla para ver el detalle por facultad y carrera.");
        Console.ReadKey();

        for (int facultad = 1; facultad <= 5; facultad++)
        {
            for (int carrera = 1; carrera <= 3; carrera++)
            {
                if (contadorPorCarrera[facultad - 1, carrera - 1] == 0)
                    continue;

                double notaMasAlta = 0;
                double notaMasBaja = 10;

                int aprobadosNota = 0;
                int reprobadosNota = 0;

                int aprobadosAsistencia = 0;
                int reprobadosAsistencia = 0;
                int conAsistencia = 0;

                int cantidadEstudiantes = 0;

                for (int i = 0; i < totalEstudiantes; i++)
                {
                    if (facultadEst[i] != facultad || carreraEst[i] != carrera)
                        continue;

                    cantidadEstudiantes++;
                    double sumaMateriasEstudiante = 0;

                    for (int materia = 0; materia < 3; materia++)
                    {
                        double promedioMateria = PromedioMateria(i, materia);
                        sumaMateriasEstudiante += promedioMateria;

                        if (promedioMateria > notaMasAlta)
                            notaMasAlta = promedioMateria;

                        if (promedioMateria < notaMasBaja)
                            notaMasBaja = promedioMateria;
                    }

                    double promedioEstudiante = Math.Round(sumaMateriasEstudiante / 3, 2);

                    if (promedioEstudiante >= 6.0)
                        aprobadosNota++;
                    else
                        reprobadosNota++;

                    if (clasesTotalesArr[i] > 0)
                    {
                        conAsistencia++;
                        if (porcentajeAsistenciaArr[i] >= 75)
                            aprobadosAsistencia++;
                        else
                            reprobadosAsistencia++;
                    }
                }

                Console.Clear();
                Console.WriteLine(NombreFacultad(facultad) + " - " + NombreCarrera(facultad, carrera));
                Console.WriteLine("Cantidad de estudiantes: " + cantidadEstudiantes);
                Console.WriteLine("Nota más alta: " + notaMasAlta);
                Console.WriteLine("Nota más baja: " + notaMasBaja);
                Console.WriteLine("Aprobados por nota: " + aprobadosNota + " (" + Math.Round((double)aprobadosNota / cantidadEstudiantes * 100, 2) + "%)");
                Console.WriteLine("Reprobados por nota: " + reprobadosNota + " (" + Math.Round((double)reprobadosNota / cantidadEstudiantes * 100, 2) + "%)");

                if (conAsistencia == 0)
                {
                    Console.WriteLine("Asistencia: No hay asistencia registrada todavía.");
                }
                else
                {
                    Console.WriteLine("Aprobados por asistencia: " + aprobadosAsistencia + " (" + Math.Round((double)aprobadosAsistencia / conAsistencia * 100, 2) + "%)");
                    Console.WriteLine("Reprobados por asistencia: " + reprobadosAsistencia + " (" + Math.Round((double)reprobadosAsistencia / conAsistencia * 100, 2) + "%)");
                }

                Console.WriteLine(". . . . . . . . . . . . . . . . . . . . . .");
                Console.WriteLine("Presione cualquier tecla para continuar.");
                Console.ReadKey();
            }
        }
    }

    //8. Función para mostrar el ranking de alumnos por promedio final, mostrando los 10 mejores promedios y sus datos
    static void MostrarRanking()
    {
        Console.Clear();
        Console.WriteLine(". . . RANKING GENERAL DE LA UNIVERSIDAD . . .");

        int mejorUniversidad = -1;
        int peorUniversidad = -1;
        double puntajeMasAlto = -1;
        double puntajeMasBajo = 11;

        for (int i = 0; i < totalEstudiantes; i++)
        {
            if (clasesTotalesArr[i] == 0)
                continue;

            double puntaje = PuntajeEstudiante(i);

            if (puntaje > puntajeMasAlto)
            {
                puntajeMasAlto = puntaje;
                mejorUniversidad = i;
            }

            if (puntaje < puntajeMasBajo)
            {
                puntajeMasBajo = puntaje;
                peorUniversidad = i;
            }
        }

        if (mejorUniversidad == -1)
        {
            Console.WriteLine("No hay suficientes datos todavía (se necesita nota y asistencia registradas).");
        }
        else
        {
            Console.WriteLine("Mejor estudiante: " + nombre[mejorUniversidad] + " - Puntaje: " + puntajeMasAlto);
            Console.WriteLine("Peor estudiante: " + nombre[peorUniversidad] + " - Puntaje: " + puntajeMasBajo);
        }

        Console.WriteLine(". . . . . . . . . . . . . . . . . . . . . .");
        Console.WriteLine("Presione cualquier tecla para ver el ranking por facultad y carrera.");
        Console.ReadKey();

        for (int facultad = 1; facultad <= 5; facultad++)
        {
            for (int carrera = 1; carrera <= 3; carrera++)
            {
                if (contadorPorCarrera[facultad - 1, carrera - 1] == 0)
                    continue;

                int mejorCarrera = -1;
                int peorCarrera = -1;
                double puntajeAltoCarrera = -1;
                double puntajeBajoCarrera = 11;

                int aprobados = 0;
                int reprobados = 0;
                int cantidadEstudiantes = 0;

                for (int i = 0; i < totalEstudiantes; i++)
                {
                    if (facultadEst[i] != facultad || carreraEst[i] != carrera)
                        continue;

                    cantidadEstudiantes++;

                    if (PromedioEstudiante(i) >= 6.0)
                        aprobados++;
                    else
                        reprobados++;

                    if (clasesTotalesArr[i] == 0)
                        continue;

                    double puntaje = PuntajeEstudiante(i);

                    if (puntaje > puntajeAltoCarrera)
                    {
                        puntajeAltoCarrera = puntaje;
                        mejorCarrera = i;
                    }

                    if (puntaje < puntajeBajoCarrera)
                    {
                        puntajeBajoCarrera = puntaje;
                        peorCarrera = i;
                    }
                }

                Console.Clear();
                Console.WriteLine(NombreFacultad(facultad) + " - " + NombreCarrera(facultad, carrera));
                Console.WriteLine("Aprobados: " + Math.Round((double)aprobados / cantidadEstudiantes * 100, 2) + "%");
                Console.WriteLine("Reprobados: " + Math.Round((double)reprobados / cantidadEstudiantes * 100, 2) + "%");

                if (mejorCarrera == -1)
                    Console.WriteLine("No hay suficientes datos de asistencia para el ranking todavía.");
                else
                {
                    Console.WriteLine("Mejor estudiante: " + nombre[mejorCarrera] + " - Puntaje: " + puntajeAltoCarrera);
                    Console.WriteLine("Peor estudiante: " + nombre[peorCarrera] + " - Puntaje: " + puntajeBajoCarrera);
                }

                Console.WriteLine(". . . . . . . . . . . . . . . . . . . . . .");
                Console.WriteLine("Presione cualquier tecla para continuar.");
                Console.ReadKey();
            }
        }
    }

    //9. Función para eliminar un estudiante, seleccionando facultad, carrera y estudiante, y confirmando la eliminación
    static void EliminarEstudiante()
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
        Console.WriteLine("Estudiante a eliminar: " + nombre[estudiante] + " - Carnet: " + carnet[estudiante]);
        Console.WriteLine("¿Está seguro que desea eliminarlo? (SI/NO)");
        string confirmar = LeerTexto("Respuesta: ").ToUpper();

        if (confirmar != "SI")
        {
            Console.WriteLine("Eliminación cancelada.");
            Console.ReadKey();
            return;
        }

        contadorPorCarrera[facultadEst[estudiante] - 1, carreraEst[estudiante] - 1]--;

        for (int i = estudiante; i < totalEstudiantes - 1; i++)
        {
            nombre[i] = nombre[i + 1];
            carnet[i] = carnet[i + 1];
            edadEst[i] = edadEst[i + 1];
            facultadEst[i] = facultadEst[i + 1];
            carreraEst[i] = carreraEst[i + 1];
            clasesTotalesArr[i] = clasesTotalesArr[i + 1];
            clasesAsistidasArr[i] = clasesAsistidasArr[i + 1];
            porcentajeAsistenciaArr[i] = porcentajeAsistenciaArr[i + 1];

            for (int materia = 0; materia < 3; materia++)
                for (int periodo = 0; periodo < 3; periodo++)
                    notas[i, materia, periodo] = notas[i + 1, materia, periodo];
        }

        totalEstudiantes--;

        Console.WriteLine("Estudiante eliminado con éxito.");
        Console.WriteLine("Presione cualquier tecla para continuar.");
        Console.ReadKey();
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

    //7. Función para leer y validar las clases asistidas (no puede ser mayor a las clases totales)
    static int LeerClasesAsistidas(string mensaje, int clasesTotales)
    {
        int valor;
        do
        {
            valor = LeerEntero(mensaje);

            if (valor > clasesTotales)
                Console.WriteLine("Las clases asistidas no pueden ser mayores a las clases totales. Intente de nuevo.");

        } while (valor > clasesTotales);

        return valor;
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

    //5. Función para obtener el nombre de la facultad según su número
    static string NombreFacultad(int facultad)
    {
        switch (facultad)
        {
            case 1: return "Ciencias Humanisticas";
            case 2: return "Ciencias Empresariales";
            case 3: return "Ingeniería y Arquitectura";
            case 4: return "Ciencias de la Salud";
            default: return "Maestrías";
        }
    }

    //6. Función para obtener el nombre de la carrera según la facultad y su número
    static string NombreCarrera(int facultad, int carrera)
    {
        switch (facultad)
        {
            case 1:
                switch (carrera)
                {
                    case 1: return "Licenciatura en comunicaciones y periodismo";
                    case 2: return "Licenciatura en diseño Gráfico";
                    default: return "Licenciatura en idioma inglés";
                }
            case 2:
                switch (carrera)
                {
                    case 1: return "Licenciatura en contaduría pública";
                    case 2: return "Licenciatura en Administración de empresas";
                    default: return "Licenciatura en ciencias jurídicas";
                }
            case 3:
                switch (carrera)
                {
                    case 1: return "Ingeniería Civil";
                    case 2: return "Ingeniería en desarrollo de software";
                    default: return "Arquitectura";
                }
            case 4:
                switch (carrera)
                {
                    case 1: return "Doctorado en Medicina";
                    case 2: return "Licenciatura en Enfermería";
                    default: return "Licenciatura en Química y Farmacia";
                }
            default:
                switch (carrera)
                {
                    case 1: return "Maestría en Educación";
                    case 2: return "Maestría en Administración de Empresas";
                    default: return "Maestría en Ingeniería";
                }
        }
    }

    //7. Función para calcular el promedio general de un estudiante (promedio de sus 3 materias)
    static double PromedioEstudiante(int estudiante)
    {
        double suma = 0;
        for (int materia = 0; materia < 3; materia++)
            suma += PromedioMateria(estudiante, materia);

        return Math.Round(suma / 3, 2);
    }

    //8. Función para calcular el puntaje combinado de un estudiante (50% nota, 50% asistencia)
    static double PuntajeEstudiante(int estudiante)
    {
        double notaEstudiante = PromedioEstudiante(estudiante);
        double asistenciaEnEscalaDiez = porcentajeAsistenciaArr[estudiante] / 10;

        return Math.Round((notaEstudiante + asistenciaEnEscalaDiez) / 2, 2);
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