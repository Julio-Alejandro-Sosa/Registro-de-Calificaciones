# Registro de Calificaciones (frmNotas)

**Nombre:** Julio Sosa
**Matrícula:**  2023-3904

## De qué trata el programa
Este proyecto es una aplicación de escritorio hecha en C# con Windows Forms para registrar las notas de los estudiantes de un curso. La idea es ingresar las tres calificaciones de cada alumno, calcular su promedio al instante y saber si aprobó o reprobó, mientras el programa va llevando la cuenta general del grupo (cuántos pasaron, cuántos quedaron, el promedio del curso y la nota más alta).

Funcionamiento (Entrada, Proceso y Salida)

Datos de entrada
Matrícula (`txtMatricula`): el código del estudiante (no puede ir vacío).
Nombre (`txtNombre`): el nombre completo del alumno (solo letras, sin números ni símbolos).
Notas (`txtNota1`, `txtNota2`, `txtNota3`): las tres calificaciones, que tienen que ser números entre 0 y 100.

Proceso
- Antes de calcular, el programa revisa que todo esté bien escrito usando `ErrorProvider`. Si hay algún error o falta un dato, marca el campo y saca un aviso en pantalla.
- Calcula el promedio sumando las tres notas y dividiendo entre 3. Si saca 70 o más, aprueba; si saca menos de 70, reprueba (y lanza una advertencia avisando que el promedio es bajo).
- Al darle a **Registrar**, muestra el promedio y el estado, suma los datos a los contadores del curso y bloquea el botón de registrar para no duplicar ese alumno por accidente.
- Con el botón **Nuevo** se limpian los cuadros de texto y se vuelve a activar el botón de registrar, pero sin borrar las estadísticas que ya se llevan del curso.
- El botón **Resumen** muestra cómo va el grupo completo (y avisa si todavía no hay nadie registrado), y **Salir** pregunta si de verdad quieres cerrar el programa.

Salida
- El promedio y si está Aprobado o Reprobado directamente en las etiquetas del formulario.
- El conteo de aprobados, reprobados, promedio general del curso y el promedio más alto.
- Los mensajes de alerta (`MessageBox`) y los iconos de error (`ErrorProvider`) cuando se mete un dato incorrecto.
