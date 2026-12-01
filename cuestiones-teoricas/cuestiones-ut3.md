# Cuestiones teóricas UT3
## 1. De .cshtml a HTML

- ¿De qué parte del .cshtml sale cada uno?
    WriteLiteral sale del HTML y del texto fijo que escribimos en Status.cshtml
    Write sale de las expresiones Razor que empiezan por @, como @Model.FechaHora o @Model.Servidor, y que muestran datos dinámicos.
- ¿Por qué no hay ningún .cshtml dentro del contenedor?
    Porque Razor transforma y compila los archivos .cshtml por lo que no necesita los archivos .cshtml originales para generar las páginas.

## 2. Tecnologías

- ¿Cómo marca cada una el código?
    PHP: utiliza <?php ... ?> y <?= ... ?> para mostrar resultado
    ASP clásico: utiliza <% ... %> y <%= ... %> para mostrar resultado
    Razor: utiliza @
- ¿Qué hemos ganado al pasar de MapGet a Razor Pages?
    Separar lógica de HTML y así que no esté todo mezclado
- Comparación de Program.cs
    Se utiliza app.MapRazorPages().
    Se utiliza PageModels para gestionar los datos.
    Ahora Program.cs se encarga principalmente de configurar los servicios y el funcionamiento de la aplicación y no de la configuración de las páginas.

## 3. Etiquetas de código

- Expresión implícita
    <h2>@Model.Surplus.Product</h2>

- Expresión explícita
    <p>Nota del productor: @(Model.Surplus.Note ?? "Sin observaciones")</p>

- Bloque
    @{
    ViewData["Title"] = "Excedente destacado";
    }

- Símbolo
    <p>Escríbenos a info@novaharvest.es o síguenos en @@novaharvest</p>

- Comentario:
    @* 
    PHP: 
    <p>Precio de excedente: <?= number_format($discountedPrice, 2) ?> € / kg</p>
    ASP:
    <p>Precio de excedente: <%= FormatNumber(discountedPrice, 2) %> € / kg</p>
    *@

- ¿Por qué info@novaharvest.es no necesita @@ y @novaharvest sí?
    Porque Razor en la primera @ reconoce que pertenece a un correo, sin embargo en la segunda como empieza por @ necesita llevar @@, sino Razor lo interpreta como código 

## 4. Sintaxis

- ¿Por qué el primero no compila y el segundo sí, aunque el resultado esté mal? 
    El primero no compila porque no existe algo llamado SurplusPrize y en el segundo compila pero no el resultado está mal porque en el simbolo * hay un espacio y Razor considera que ha terminado.
- ¿Cómo se corrige el segundo?
    @(Model.Surplus.PricePerKg * 0.7m)

## 5. Efectos en el documento

- ¿Qué ha hecho Razor y por qué?
    Razor ha codificado los caracteres especiales HTML como < y > para que el navegador los muestre como texto y no como etiquetas. Y lo hace para prevenir ataques XSS.

- ¿Qué podría pasar con @Html.Raw?
    Si utilizáramos @Html.Raw y un usuario malintencionado introdujera código HTML podría insertar un script que robara información o modificara la página.

- A:
    <p>Días para consumirlo: 5</p>
    <button>Reservar</button>
    No aparece class porque no es urgente. Tampoco aparece disabled porque el excedente no está agotado.

- C:
    <p>Días para consumirlo: 5</p>
    <button disabled="disabled">Reservar</button>
    El botón tiene disabled porque los kilos disponibles son 0 y el excedente está agotado.

- D:
    <p class="urgent">Días para consumirlo: 1</p>
    <button>Reservar</button>
    Aparece class="urgent" porque solo queda un día para consumirlo. El botón no tiene disabled porque todavía quedan kilos disponibles.

## 6. Directivas

    Directiva / fichero         ¿Qué hace?                                                                  ¿Qué comportamiento modifica?
    @page	                Convierte el .cshtml en una página Razor accesible mediante una ruta.	    Permite acceder a la página mediante una URL.
    @page "/ticket"	        Define una ruta personalizada para la página.	                            Cambia la ruta predeterminada por /ticket.
    @model	                Indica la clase que proporciona los datos a la página.	                    Permite acceder a las propiedades del PageModel mediante @Model.
    @using	                Importa un espacio de nombres.	                                            Evita tener que escribir el nombre completo de las clases.
    @namespace	            Define el espacio de nombres de las páginas Razor generadas.	            Cambia el namespace predeterminado de las páginas.
    @inject	                Permite recibir un servicio de la inyección de dependencias.	            Permite utilizar servicios desde la página Razor.
    _ViewStart.cshtml	    Establece configuraciones iniciales para las páginas.	                    En nuestro proyecto establece el layout común _Layout.
    Layout = null	        Desactiva el uso de un layout.	                                            La página no utiliza la estructura común de cabecera, menú y pie.

- ¿Por qué /reservations/ticket da 404?
    Porque la página la hemos "llamado" @page "/ticket"

## 7. Tipos y operadores

        Dato            Tipo	Operadores	    ¿Por qué ese tipo?
    AvailableKg	        int	        -	    Son kilos enteros disponibles.
    Boxes	            int	        /	    Representa el número de cajas completas.
    LooseKg	            int	        %	    Obtiene los kilos que sobran después de llenar cajas.
    DiscountedPrice	    decimal	    * -	    Es un precio, por lo que necesitamos precisión decimal.
    SurplusValue	    decimal	    *	    Es el valor monetario total del excedente.
    ConsumeBefore	    DateTime	+   	Representa una fecha concreta.
    DaysToConsume	    int	        -	    Es la diferencia de días entre dos fechas.
    Status	            string		        Almacena un texto que indica el estado.
    IsUrgent	        bool	    <= &&	Indica si se cumple una condición de urgencia.
    IsSoldOut	        bool	    ==	    Indica si se ha agotado el producto.

- ¿Por qué RemainingKg / BoxKg da cajas completas?
    Porque ambos son tipo int y por eso da numeros enteros

- ¿Qué pasaría si los kilos fueran decimal?
    Pues 223,5 / 5 = 44,7
    Obtendríamos 44,7 cajas y sobraría 0,7 cajas y no podemos contar así cajas enteras. Tendriamos que redondear y poner los kg que sobran.

- ¿Qué escribe Razor si muestras directamente un bool?
    Devuelve el valor booleano en texto ya sea True o False

- ¿Y un null?
    No mostraría nada

## 8. Cultura

- En mi caso no he notado diferencia porque eso hace que se pongan en español y si lo desactivo mi Window ya de por si tiene español, entonces por eso no se nota la diferencia de tenerla o no.

## 9. Ámbito

-  Con SiteStats, ¿qué ve otro navegador, y qué pasa tras docker compose restart backend?
    Pues con otro navegador se ve lo mismo y si recargo se aumenta en los dos

- ¿Qué ocurre tras docker compose restart backend?
    Que el contador vuelve a empezar desde 0

- ¿Por qué el layout no puede leer una variable de Status.cshtml?
    Son archivos diferentes. La variable local que declaras en la página solo existe dentro de esa página y el layout no puede acceder a ella.

- ¿Cómo recibe el título?
    Se utiliza ViewData, que permite compartir datos entre la página y el layout.

## 10. PageModel

-  ¿Qué has puesto en SurplusModel y qué en Surplus.cshtml, y por qué?
    En Surplus.cshtml.cs he puesto los datos y los cálculos, como los kilos disponibles, el descuento y las cajas. En Surplus.cshtml he puesto el HTML que muestra esos datos al usuario.
    Y lo he hecho así para separar la parte lógica con el HTML.

- Cita un cálculo concreto
    AvailableKg = Surplus.AvailableKg - Surplus.ReservedKg;

- Si cargas /surplus tres veces, ¿cuántos objetos SurplusModel se crean y cuánto vive cada uno? 
    Se crean 3 , uno por petición y duran hasta que deje de utilizarse o se cierre el docker o el servidor

- ¿Y el contador de SiteStats? 
    Al ser un contador estático se comparte entre todas las peticiones y se mantiene mientras el servidor siga activo.

    