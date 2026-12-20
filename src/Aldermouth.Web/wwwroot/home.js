// The list and the map light each other.
const pairs = document.querySelectorAll("[data-subject]");
const light = (subject) => pairs.forEach((part) => part.classList.toggle("on", part.dataset.subject === subject));
for (const part of pairs) {
  for (const type of ["pointerenter", "focusin"]) part.addEventListener(type, () => light(part.dataset.subject));
  for (const type of ["pointerleave", "focusout"]) part.addEventListener(type, () => light(null));
}
