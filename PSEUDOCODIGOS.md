Ejercicio 1: Declaración de variables
INICIO
    DEFINIR anioNacimiento COMO ENTERO
    DEFINIR nombre COMO CADENA
    DEFINIR edadMeses COMO REAL

    ESCRIBIR "listo"
FIN

Ejercicio 2: Leé y guarda el año de nacimiento del usuario, su nombre, y su edad.meses
INICIO
    LEER nombre
    LEER anioNacimiento
    LEER edadMeses
FIN

Ejercicio 3: Si el año de nacimiento es menor de 2000, imprimir naciste antes del segundo milenio
INICIO
    SI anioNacimiento < 2000 ENTONCES
        ESCRIBIR "Naciste antes del segundo milenio."
    SINO SI anioNacimiento < 2018 ENTONCES
        ESCRIBIR "Naciste antes de la pandemia."
    SINO
        ESCRIBIR "Naciste después de la pandemia."
    FIN SI
FIN

Ejercicio 4: ¿Cuántos lustros has vivido?
INICIO
    edadAnios ← edadMeses / 12

    PARA i DESDE 0 HASTA edadAnios CON PASO 5 HACER
        ESCRIBIR "Lustro ", i/5
    FIN PARA
FIN

Ejercicio 5: Verificación de contraseña
INICIO
    contraseniaSecreta ← "1234"
    intentos ← 0
    acceso ← FALSO
    
        SI intento = contraseniaSecreta ENTONCES
            ESCRIBIR "Contraseña correcta."
            acceso ← VERDADERO
        SINO
            ESCRIBIR "Contraseña incorrecta."
        FIN SI
    HASTA QUE acceso = VERDADERO O intentos = 3
FIN


Ejercicio 6. Mostrar mensaje si la contraseña es incorrecta.

(ya incluido en el anterior, pero aquí lo pongo separado)

INICIO
    SI intento = contraseniaSecreta ENTONCES
        ESCRIBIR "Contraseña correcta."
        TERMINAR PROGRAMA
    SINO
        ESCRIBIR "Contraseña incorrecta."
        PERMITIR OTRO INTENTO (máximo 3 veces)
    FIN SI

    SI se cumplen 3 intentos sin acierto ENTONCES
        TERMINAR PROGRAMA (sin más mensajes)
    FIN SI
FIN