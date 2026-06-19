## ApiClarosNatali

## Trabajo Práctico N° 4 - Blazor Hybrid

### Alumna

Natali Claros

## Descripción

En este trabajo práctico se desarrolló una aplicación utilizando .NET MAUI Blazor Hybrid para conectarse a una API REST.

La aplicación consume información de Fake Store API mediante HttpClient y permite realizar operaciones utilizando los métodos HTTP GET, POST, PUT y DELETE.

## API utilizada

https://fakestoreapi.com

## Tecnologías utilizadas

* .NET MAUI
* Blazor Hybrid
* C#
* HttpClient
* Bootstrap
* Fake Store API

## Funcionalidades implementadas

* Mostrar productos.
* Agregar productos.
* Modificar productos.
* Eliminar productos.
* Visualizar imágenes de productos.
* Adaptar la interfaz al tamaño de la pantalla mediante diseño responsive.

## Configuración de HttpClient

La conexión con la API se realiza mediante HttpClient configurado en el archivo MauiProgram.cs.

La URL base utilizada es:

https://fakestoreapi.com/

## Páginas implementadas

### Productos

Ruta:

/productos

Archivo:

Productos.razor

Descripción:

Permite visualizar el listado de productos obtenidos desde la API. También permite eliminar productos seleccionados.

Endpoints utilizados:

GET https://fakestoreapi.com/products

DELETE https://fakestoreapi.com/products/{id}

Respuesta obtenida:

Se muestra el listado de productos y un mensaje indicando si el producto fue eliminado correctamente.

### Agregar Producto

Ruta:

/agregar-producto

Archivo:

AgregarProducto.razor

Descripción:

Permite registrar un nuevo producto mediante un formulario.

Endpoint utilizado:

POST https://fakestoreapi.com/products

Respuesta obtenida:

Se muestra un mensaje indicando que el producto fue agregado correctamente.

### Modificar Producto

Ruta:

/modificar-producto

Archivo:

ModificarProducto.razor

Descripción:

Permite modificar la información de un producto existente.

Endpoint utilizado:

PUT https://fakestoreapi.com/products/{id}

Respuesta obtenida:

Se muestra un mensaje indicando que el producto fue modificado correctamente.

## Evidencias de funcionamiento

### Listado de productos

![Productos](Capturas/productos.png)

### Agregar producto

![Agregar](Capturas/agregar_producto.png)

### Modificar producto

![Modificar](Capturas/modificar_producto.png)

### Eliminar producto

![Eliminar](Capturas/eliminar_producto.png)

### Diseño Responsive

![Responsive](Capturas/responsive.png)

## Métodos HTTP implementados

* GET
* POST
* PUT
* DELETE

## Conclusión

Este trabajo permitió aplicar el consumo de servicios REST mediante HttpClient dentro de una aplicación .NET MAUI Blazor Hybrid.

Se implementaron los métodos GET, POST, PUT y DELETE para consultar, agregar, modificar y eliminar productos provenientes de una API externa. Además, se incorporó navegación entre páginas, comunicación con servicios web y adaptación de la interfaz a diferentes tamaños de pantalla.
