Descripcion General

Esta aplicación de consola desarrollada en C# permite realizar operaciones matemáticas sobre una lista dinámica de números.

El sistema soporta las siguientes operaciones:

- Suma
- Resta
- Multiplicación
- División



La aplicación permite al usuario seleccionar el tipo de dato numérico con el que desea trabajar:

- int
- double

El proyecto implementa conceptos de Programación Orientada a Objetos, Genéricos y Delegados para garantizar reutilización de código, flexibilidad y escalabilidad.



Funcionamiento del Programa

El programa utiliza una lista interna donde el usuario puede agregar números y posteriormente realizar operaciones matemáticas sobre ellos.


En la clase ListaNumeros<T>:

AgregarNumero(T numero): Recibe un elemento del tipo definido y lo añade a la lista interna.

MostrarLista(): Recorre la colección y muestra todos los números ingresados hasta el momento. Si la lista está vacía, notifica al usuario.

RealizarOperacion(OperacionMatematica operacion): Es el núcleo del procesamiento. Toma un delegado como parámetro y lo aplica secuencialmente a través de todos los números de la lista para obtener un resultado final.




En la clase Program:

Sumar, Restar, Multiplicar, Dividir: Métodos estáticos que realizan la operación básica entre dos variables de tipo double. Estos métodos se pasan como argumentos al método RealizarOperacion.

EjecutarMenuInt / EjecutarMenuDouble: Controlan el flujo de la interfaz de usuario, validando las entradas y gestionando la interacción según el tipo de dato elegido.




3. Uso de Genéricos y Delegados
Genéricos (<T>)
Se utiliza una clase genérica ListaNumeros<T> para permitir que la estructura de datos sea independiente del tipo de número. Esto evita la duplicación de código (no necesitamos una clase para enteros y otra para decimales) y permite que el programa sea escalable a otros tipos como float o decimal con cambios mínimos.

Delegados
Se define el delegado delegate double OperacionMatematica(double a, double b). Este actúa como un "puntero a funciones", permitiendo que el método RealizarOperacion sea completamente agnóstico a la operación que está realizando. Gracias a esto, podemos pasarle cualquier función que sume, reste o incluso operaciones más complejas sin modificar la lógica interna de la clase.


 

4. Descripción de las Excepciones Manejadas
El programa incluye un robusto sistema de control de errores para asegurar la estabilidad:

FormatException: 

Capturada cuando el usuario intenta ingresar texto o caracteres no numéricos en los campos donde se espera un número.

DivideByZeroException: 

Lanzada y capturada específicamente cuando se intenta realizar una división donde el divisor es cero, evitando que la aplicación se cierre inesperadamente.

InvalidOperationException: 

Se utiliza para controlar la lógica del negocio, específicamente para evitar que se intenten realizar cálculos si la lista cuenta con menos de dos elementos.

Exception (General): 

Se utiliza de forma preventiva para capturar cualquier otro error imprevisto y mostrar un mensaje claro al usuario.
