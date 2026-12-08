# Integrantes

Elvin Mota Cueto #14

# Descripción del proyecto

El proyecto que trata de un programa que permite añadir productos a una tienda mediante clases y objetos, ingresando los campos:
codigo, nombre, precio y existencia.

# Entrada:

-nombre
-codigo
-precio
-existencia
-unidades a reabastecer
-unidades a vender

# Proceso

El programa hace lo siguiente:

-te pide los datos uno por uno, los evalua, y se ingresan a los objetos en caso de que no se incumpla nada, luego
te pregunta las unidades que quieres reabastecer o vender.

# Salida

el programa muestra:
las funciones que se le indiquen, ya sea mostrarinformacion(), reabastecer() o vendeer();


# Tecnologías utilizadas

-Lenguaje c#

-uso de git para controlar las versiones

-Plataforma para guardar el code GitHub

# Capturas de pantalla del programa ejecutado

Escenario 1:



<img width="959" height="469" alt="Captura de pantalla 2026-12-07 223138" src="https://github.com/user-attachments/assets/17f9d5ab-99ea-4b03-b8d0-ed4a3f783d11" />

-validación de campo nombre al dejarlo vacio.

Escenario 2:

<img width="581" height="165" alt="Captura de pantalla 2026-12-07 224831" src="https://github.com/user-attachments/assets/89529261-c6b0-4069-8103-0b59c2153bf5" />


-se valida el campo precio al ponerle un valor negativo (por el throw se cierra el programa)

Escenario 3:

<img width="883" height="120" alt="Captura de pantalla 2026-12-07 225244" src="https://github.com/user-attachments/assets/ca8a3fe2-45e7-4c3f-8636-2ecfd5648707" />



-al momento de que el campo unidades para vender brepasa de la cantidad de existencia de este mismo el Throw cierra el programa

