const root = document.documentElement;
const btn = document.getElementById("btnTema");
const ano = document.getElementById("ano");

// Preenchendo ano atual
ano.textContent = new Date().getFullYear();

//Trocando tema
btn.addEventListener("click", () =>{
    const escuro = root.getAttribute("data-tema") === 'escuro'
    escuro ? root.removeAttribute("data-tema") : root.setAttribute("data-tema", "escuro")
})