# evaluacion2
Evalúa críticamente la respuesta de la IA.
¿La IA confundió sobrecarga con sobrescritura?
En la clase Tablet la IA nos había entregado un método utilizando la sobrecarga, ya que el método CalcularMantenimiento proveniente de la clase base Dispositivos, contenía un parámetro llamado extra pero esto no va con los principios del Polimorfismo donde se debería usar la sobreescritura en un método entre las distintas clases derivadas para poder evidenciar el correcto funcionamiento, y por esto, aunque la clase Tablet nombrara el método si no lo sobrescribía, el cálculo correcto no se mostraría en el formulario sino que mostraría siempre el costo base
¿Propuso usar new en lugar de override?
No, siempre propuso utilizar el override a excepción de la clase Tablet
¿La firma del método coincide con la de la clase base?
Siempre coincidía pero cambió en la clase Tablet donde sugería dejar el parámetro extra, pero no funcionaría ya que por ejemplo en el forms1.cs, cuando se llama al método CalcularMantenimiento, no se le asigna un valor a este parámetro así que el programa “omite” el cálculo y por eso también a la hora de ejecutar pruebas con el código inicial, el costo base de Tablet siempre era el mismo.
Reflexión escrita (6–8 líneas):
¿Qué parte de la respuesta de la IA fue correcta y cuál debí corregir manualmente?
La IA se encargó de entregarnos el código corregido cambiando los new por override para sobrescribir el método, pero falló en la sintaxis de la clase Tablet, y en la clase Celular devolvía siempre el mismo valor escrito originalmente(100000), y por esto no se aplicaba el cálculo en el forms ya que aparecía el mismo valor; para corregir esto tuvimos en cuenta los datos de prueba e inferimos que el correcto proceso de su costo era multiplicado por el 10%, y con este cambio se pudo evidenciar el correcto funcionamiento
¿Qué aprendí del uso crítico de la IA?
La IA es en la actualidad un recurso que no puede dejarse de lado, ya que es un apoyo que puede ayudarnos en cualquier ámbito que se desee, y en este campo de la programación siempre nos está enseñando nuevas tecnologías y maneras de codificar distintas; pero hay que tener en cuenta que en ocasiones puede entregarnos un código genérico que no se adapta a las necesidades y problemáticas que actualmente queremos evolucionar y mejorar. Por esto es importante que siempre seamos críticos en cuanto a la información que la IA nos brinda, para que podamos entender nuestro propio código y con esto podamos mejorarlo en un futuro  de manera independiente.
