const roleSelect = document.getElementById("roleSelect");
const doctorFields = document.getElementById("doctorFields");

function toggleFields() {
    const isDoctor = roleSelect.value === "Doctor";

    doctorFields.style.display =
        isDoctor ? "block" : "none";

    doctorFields.querySelectorAll("input, select").forEach(field => {
        field.disabled = !isDoctor;
    });
}

roleSelect.addEventListener("change", toggleFields);

toggleFields();