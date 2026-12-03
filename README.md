**Gimnasio Fitzona - Formulario de Inscripción Mensual**

**Nombre y matrícula del estudiante**
* **Nombre:** Cristian Oscar Báez Mota
* **Matrícula:** 2026-1169

**Descripción del programa**
Aplicación de escritorio desarrollada en C# (Windows Forms) para gestionar y calcular el costo mensual de inscripción en **Gimnasio Fitzona**. El sistema valida los datos ingresados por el usuario, habilita los servicios adicionales únicamente tras elegir un plan y calcula automáticamente descuentos o recargos según el método de pago seleccionado.

**Datos de entrada, proceso y salida**

**Datos de entrada**
* **Datos del cliente:** Nombre completo (`txtNombre`), teléfono (`txtTelefono`) y edad (`nudEdad`, rango permitido de 14 a 80 años).
* **Plan mensual (`grpPlan`):** Básico (`RD$ 1,200.00`), Estándar (`RD$ 1,800.00`) o Premium (`RD$ 2,500.00`).
* **Servicios adicionales (`grpServicios`):** Entrenador personal (`RD$ 1,000.00`), Casillero (`RD$ 300.00`) y Clases de spinning (`RD$ 500.00`).
* **Forma de pago (`grpPago`):** Efectivo, Tarjeta o Transferencia.

**Proceso**
1. Verifica que el nombre y el teléfono no estén vacíos, que la edad esté entre 14 y 80 años y que se haya seleccionado un plan y una forma de pago.
2. Suma el costo base del plan elegido más los servicios adicionales marcados para obtener el **Subtotal**.
3. Evalúa la forma de pago:
   * **Efectivo:** aplica un **5%** de descuento sobre el subtotal.
   * **Tarjeta:** aplica un **3%** de recargo sobre el subtotal.
   * **Transferencia:** sin descuento ni recargo (`RD$ 0.00`).
4. Calcula el monto final mediante la fórmula: `Total = Subtotal - Descuento + Recargo`.

**Datos de salida**
* Muestra el panel de resumen (`pnlResumen`) con el desglose formateado en pesos dominicanos (`RD$ 0.00`) para **Subtotal**, **Descuento**, **Recargo** y **TOTAL A PAGAR**.

**Capturas del formulario**

**1. Estado inicial**
<img width="1017" height="885" alt="image" src="https://github.com/user-attachments/assets/89166be5-3826-407d-994b-e74d76294b60" />


**2. Cálculo realizado**
<img width="1016" height="882" alt="image" src="https://github.com/user-attachments/assets/f5e3d7a9-9a9c-40e6-9788-a1f0e5f376ab" />


**3. Mensaje de validación**
<img width="1020" height="881" alt="image" src="https://github.com/user-attachments/assets/fee70767-b2dd-4210-ab7f-058d169b2c56" />
