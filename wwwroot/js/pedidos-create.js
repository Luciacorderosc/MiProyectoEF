const productoSelect = document.querySelector('select[name="productoId"]');
const cantidadInput = document.querySelector('input[name="cantidad"]');
const subtotalInput = document.getElementById('subtotal');

function calcularSubtotal() {
    const selectedOption = productoSelect.options[productoSelect.selectedIndex];
    const price = parseFloat(selectedOption.getAttribute("data-price")) || 0;
    const cantidad = parseInt(cantidadInput.value) || 0;

    const subtotal = price * cantidad;

    subtotalInput.value = subtotal.toFixed(2) + " €";
}

productoSelect.addEventListener('change', calcularSubtotal);
cantidadInput.addEventListener('input', calcularSubtotal);