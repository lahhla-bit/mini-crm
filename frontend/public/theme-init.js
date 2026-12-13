;(function () {
  try {
    var theme = localStorage.getItem('minicrm.theme') || 'system'
    var dark = theme === 'dark' || (theme === 'system' && window.matchMedia('(prefers-color-scheme: dark)').matches)
    document.documentElement.classList.toggle('dark', dark)
    document.documentElement.style.colorScheme = dark ? 'dark' : 'light'
  } catch {
    document.documentElement.style.colorScheme = 'light'
  }
})()
