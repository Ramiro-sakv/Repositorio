# Verificador de Triangulos

Aplicacion de escritorio desarrollada en C# con Windows Forms.

El programa permite ingresar los 3 lados de un triangulo y muestra si el triangulo es:

- Equilatero
- Isosceles
- Escaleno

Tambien valida que los datos ingresados sean numeros, que los lados sean mayores a cero y que realmente formen un triangulo.

## Requisitos

Para ejecutar el proyecto se necesita:

- Visual Studio instalado
- Soporte para aplicaciones de escritorio con .NET

## Como inicializar el programa

1. Descomprimir el archivo `VerificadorTriangulos_Entrega.zip`.

2. Abrir la carpeta descomprimida.

3. Abrir el archivo:

```text
VerificadorTriangulos.slnx
```

4. Esperar a que Visual Studio cargue el proyecto.

5. Presionar el boton verde de ejecutar o la tecla `F5`.

6. Se abrira la ventana del programa.

## Como usar el programa

1. Escribir el valor del lado A.

2. Escribir el valor del lado B.

3. Escribir el valor del lado C.

4. Presionar el boton `Verificar`.

5. El programa mostrara el tipo de triangulo.

6. Para borrar los datos, presionar el boton `Limpiar`.

## Archivos principales

- `Program.cs`: inicia la aplicacion.
- `Form1.cs`: contiene la logica del programa.
- `Form1.Designer.cs`: contiene el diseno de la ventana.
- `VerificadorTriangulos.csproj`: configuracion del proyecto.
- `VerificadorTriangulos.slnx`: archivo para abrir el proyecto en Visual Studio.

## Explicacion breve del funcionamiento

El programa toma los tres lados ingresados por el usuario.

Primero revisa que sean numeros validos y mayores a cero. Luego verifica si los valores cumplen la regla para formar un triangulo:

```text
ladoA + ladoB > ladoC
ladoA + ladoC > ladoB
ladoB + ladoC > ladoA
```

Si los valores forman un triangulo, se compara la igualdad de sus lados:

- Si los tres lados son iguales, es equilatero.
- Si dos lados son iguales, es isosceles.
- Si todos los lados son diferentes, es escaleno.
