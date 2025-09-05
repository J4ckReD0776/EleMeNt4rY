# Ejercicio 1
nombre = input("Por favor, ingresa tu nombre: ")
carrera = input("Por favor, ingresa tu carrera: ")
print(f"{nombre}, Bienvenido al curso de Fundamentos de Algoritmos de la carrera {carrera}")

# Ejercicio 2
# Imprimir el nombre entre comillas dobles
print(f'"{nombre}"')

# Ejercicio 3
num1 = int(input("Ingresa el primer número entero: "))
num2 = int(input("Ingresa el segundo número entero: "))

suma = num1 + num2
resta = num1 - num2
multiplicacion = num1 * num2

print(f"Suma: {suma}")
print(f"Resta: {resta}")
print(f"Multiplicación: {multiplicacion}")

# Para la división, verificamos que el divisor no sea cero
if num2 != 0:
    division = num1 / num2
    print(f"División: {division}")
else:
    print("No se puede dividir entre cero.")