// Without script, every offer is listed. With it, people see only their own.
const pick = document.querySelector(".pick");
const offers = document.querySelectorAll(".offer");
function choose() {
  const exam = pick.querySelector(":checked").value;
  for (const offer of offers) offer.hidden = offer.dataset.exam !== exam;
}
pick.hidden = false;
pick.nextElementSibling.classList.add("picked");
pick.addEventListener("change", choose);
choose();
