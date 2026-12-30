const lightbox = document.querySelector(".lightbox");

if (lightbox && typeof lightbox.showModal === "function") {
  const links = Array.from(document.querySelectorAll(".screen-image"));
  const title = document.querySelector("#lightbox-title");
  const image = lightbox.querySelector(".lightbox-image");
  const count = lightbox.querySelector(".lightbox-count");
  let activeIndex = 0;
  let opener;

  function showScreenshot(index) {
    activeIndex = (index + links.length) % links.length;
    const link = links[activeIndex];
    title.textContent = link.closest("figure").querySelector("h3").textContent;
    image.alt = link.querySelector("img").alt;
    image.src = link.href;
    count.textContent = `${activeIndex + 1} / ${links.length}`;
  }

  links.forEach((link, index) => {
    link.addEventListener("click", (event) => {
      if (event.metaKey || event.ctrlKey || event.shiftKey || event.altKey) return;
      event.preventDefault();
      opener = link;
      showScreenshot(index);
      lightbox.showModal();
    });
  });

  lightbox.querySelectorAll("[data-gallery-step]").forEach((button) => {
    button.addEventListener("click", () => {
      showScreenshot(activeIndex + Number(button.dataset.galleryStep));
    });
  });

  lightbox.addEventListener("keydown", (event) => {
    if (event.key === "ArrowLeft" || event.key === "ArrowRight") {
      event.preventDefault();
      showScreenshot(activeIndex + (event.key === "ArrowLeft" ? -1 : 1));
    }
  });

  lightbox.addEventListener("click", (event) => {
    if (event.target === lightbox) lightbox.close();
  });

  lightbox.addEventListener("close", () => opener?.focus({ preventScroll: true }));
}

document.querySelector("[data-print-deck]")?.addEventListener("click", () => window.print());
