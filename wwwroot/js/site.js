(function () {
  const navLinks = document.querySelectorAll(".app-nav-list .nav-link");
  if (!navLinks.length) {
    return;
  }

  const normalizePath = (path) => {
    const normalized = path.toLowerCase().replace(/\/+$/, "");
    return normalized || "/";
  };

  const currentPath = normalizePath(window.location.pathname);

  navLinks.forEach((link) => {
    const linkPath = normalizePath(new URL(link.href, window.location.origin).pathname);
    const isRoot = linkPath === "/";
    const isActive = isRoot
      ? currentPath === "/"
      : currentPath === linkPath || currentPath.startsWith(linkPath + "/");

    if (isActive) {
      link.classList.add("is-active");
      link.setAttribute("aria-current", "page");
    }
  });
})();
