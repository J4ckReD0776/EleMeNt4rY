import math

# Solicitar número decimal
num = float(input("Ingrese un número decimal: "))

# Raíz cuadrada
raiz_cuadrada = math.sqrt(num)

# Valor redondeado sin decimales
redondeado = round(num)

# Número al cubo
al_cubo = num ** 3

# Raíz cúbica
raiz_cubica = num ** (1/3)

# Mostrar resultados
print(f"Raíz cuadrada: {raiz_cuadrada}")
print(f"Valor redondeado: {redondeado}")
print(f"Número al cubo: {al_cubo}")
print(f"Raíz cúbica: {raiz_cubica}")



# Solicitar número en texto
texto = input("Ingrese un número (texto): ")

# Convertir a entero y calcular resto
entero = int(texto)
resto = entero % 2

# Convertir a decimal y dividir entre 3
decimal = float(texto)
division = decimal / 3

# Mostrar resultados
print(f"Resto de {entero} dividido entre 2: {resto}")
print(f"{decimal} dividido entre 3: {division}")



# Solicitar cantidad de segundos
total_segundos = int(input("Ingrese la cantidad de segundos: "))

# Calcular horas
horas = total_segundos // 3600

# Calcular minutos restantes
minutos = (total_segundos % 3600) // 60

# Calcular segundos restantes
segundos = total_segundos % 60

# Mostrar resultados
print(f"Horas: {horas}")
print(f"Minutos: {minutos}")
print(f"Segundos restantes: {segundos}")
