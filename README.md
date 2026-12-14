# Ejercicios 06: Eventos 2D
<sup> José Javier Ramos Carballo, [alu0101313313](https://github.com/alu0101313313)


## Índice

1. [Introducción](#1-introducción)
2. [Tareas a Realizar](#2-tareas-a-realizar)
3. [Desarrollo](#3-desarrollo)
4. [Conclusiones](#4-conclusiones)
5. [Bibliografía](#5-bibliografía)


## 1. Introducción
En esta práctica de la asignatura [Fundamentos del Desarrollo de Videojuegos](https://campusvirtual.ull.es/2627/doctoradoyposgrado/course/view.php?id=2627110295), nos encargaremos de realizar una serie de ejercicios relativos a como funcionan los eventos en un proyecto top-down 2D. 

## 2. Tareas a Realizar

  1. [ ] Realizar los diferentes ejercicios marcados en la [hoja de ejercicios]()

## 3. Desarrollo

Para comenzar nos encargamos de la primera tarea en la que nos pide implementar una interfaz de usuario que añada un botón para que nuestro personaje pase a modo sigilo, por tanto, añadimos un canvas a nuestro proyecto, el cual trae un sistema de eventos que nos permitirá añadir elementos interactivos como el botón que nos permitirá pasar al modo sigilo.

> [!IMPORTANT]  
> Aquí realizamos un paso opcional, en el cual, decidimos separar el sprite del personaje de su propio objeto, se forma que creamos un objeto hijo que contuviese el _Sprite Renderer_ del personaje. Esto nos beneficia dado a que la idea es que visualmente podamos modificar el sprite del personaje sin modificar el box collider del personaje.  
Esto en el código nos pide es que el _Sprite Renderer_ en el código lo recoge el hijo en el _Start_ 

```C#
void Start()
{
  rb = GetComponent<Rigidbody2D>();
  spriteRenderer = GetComponentInChildren<SpriteRenderer>();
}
```

Luego creamos un script para el movimiento en sigilo, evitando mezclar este comportamiento con el movimiento de físicas ya implementado anteriormente en el fichero [StealthMovement.cs](./Assets/Scripts/MainCharacter/StealthMode.cs) con el que conseguimos tanto cambiar el modo del personaje como la propia interfaz para indicar a que modo queremos pasar.

Para ilustrar este comportamiento lo podemos ver en el siguiente video:

![stealthMode](./Media/stealthMode.gif)

> [!IMPORTANT]  
> Aquí realizamos otro paso opcional, en el cual, ajustamos el canvas con las siguientes modificaciones en el _Canvas Scaler_, dado a que ejecutar el juego en diferentes pantallas no se conversan las proporciones del HUD haciendo imposible que se viese correctamente en otras pantallas.   
Por ello ajustamos el modo de escalado de la UI para que funcione a través del escalado del tamaño de la pantalla, lo que nos permite ajustar luego la posición deseada para el botón de sigilo en nuestro caso, consiguiendo que independientemente de la pantalla, si ejecutamos el juego en _Free Aspect_, podamos tener la UI disponible y correctamente alineada en la pantalla de juego.

![canvasScaler](./Media/canvasMod.png)



## 4. Conclusiones
Gracias a esta práctica, podemos tener unas nociones esenciales de como manejar los eventos y el HUD en un proyecto top-down 2D.

## 5. Bibliografía
1. **Enunciado de la práctica:** [https://campusvirtual.ull.es/2627/doctoradoyposgrado/mod/assign/view.php?id=23527](https://campusvirtual.ull.es/2627/doctoradoyposgrado/mod/assign/view.php?id=23527)

2. **Transparencias Eventos** [https://docs.google.com/presentation/d/1_Lexf5NOIt9sUarx3ROQ82QNplK4EPkLixw1SbEacNo/edit?slide=id.p1#slide=id.p1](https://docs.google.com/presentation/d/1_Lexf5NOIt9sUarx3ROQ82QNplK4EPkLixw1SbEacNo/edit?slide=id.p1#slide=id.p1)

