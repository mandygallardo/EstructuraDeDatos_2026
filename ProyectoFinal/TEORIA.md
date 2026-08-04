# TEORÍA – Proyecto Final Fase 1

## 1. Diferencia entre Stack y Heap

La memoria Stack almacena variables locales y datos temporales utilizados durante la ejecución de un método. Su administración es automática y permite un acceso muy rápido.

La memoria Heap se utiliza para almacenar objetos cuyo tiempo de vida puede extenderse más allá del método donde fueron creados. Su administración depende del recolector de basura (Garbage Collector), por lo que ofrece mayor flexibilidad, aunque con un costo mayor en el manejo de memoria.

---

## 2. ¿Cómo funciona Selection Sort?

Selection Sort divide el arreglo en dos partes: una ordenada y otra sin ordenar.

En cada iteración busca el elemento más pequeño de la parte no ordenada y lo intercambia con la primera posición disponible de esa sección. Este proceso continúa hasta ordenar completamente todos los elementos.

---

## 3. ¿Por qué Selection Sort realiza pocos intercambios?

Porque únicamente realiza un intercambio al finalizar cada iteración cuando encuentra un elemento menor que el actual.

A diferencia de otros algoritmos como Bubble Sort, no intercambia elementos continuamente durante las comparaciones, lo que reduce la cantidad de movimientos realizados.

---

## 4. ¿Selection Sort es un algoritmo estable?

No.

Cuando intercambia elementos puede modificar el orden relativo de elementos que tienen el mismo valor, por lo que se considera un algoritmo de ordenamiento inestable.

---

## 5. Complejidad computacional

- Mejor caso: O(n²)
- Caso promedio: O(n²)
- Peor caso: O(n²)

Selection Sort realiza prácticamente el mismo número de comparaciones independientemente del orden inicial de los datos, por lo que su complejidad permanece constante en los distintos escenarios.

---

## Conclusión

Selection Sort es un algoritmo sencillo y fácil de implementar que permite comprender el funcionamiento básico de los algoritmos de ordenamiento. Aunque no es el más eficiente para grandes volúmenes de información, destaca por realizar un número reducido de intercambios, lo que puede resultar útil en escenarios donde mover los elementos tiene un costo elevado.