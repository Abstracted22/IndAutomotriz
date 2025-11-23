
const validarForm = (p) => {
    let n = p.length - 1;
    let c = 0;
    for (let i = 0; i < n; i++) {
        if (p[i].value == "") c++;
    }
    if (c != 0) {
        alert("Ingrese todos los campos");
        return false;
    } 
    return true;
};

const form = document.getElementById("submitBtn");

form.addEventListener('click', e => {
    if (!validarForm(e.target.parentElement.parentElement)) {
        e.preventDefault();
    } else {
        alert("Registro exitoso");
        /*
        let p = e.target.parentElement.parentElement;
        for (let i = 0; i < n; i++) {
            if (p[i].type != "button") {
                p[i].value = "";
            }

        }
        */
    }
});
