// Converte qualquer imagem escolhida para JPG (máx. 1200 px) e mostra a prévia
document.querySelectorAll('input[type=file][name=Foto]').forEach(input => {
  input.addEventListener('change', async () => {
    const botao = input.form.querySelector('button.botao');
    if (!input.files[0]) return;
    botao.disabled = true;
    try {
      const img = await createImageBitmap(input.files[0]);
      const k = Math.min(1, 1200 / Math.max(img.width, img.height));
      const c = document.createElement('canvas');
      c.width = img.width * k; c.height = img.height * k;
      const g = c.getContext('2d');
      g.fillStyle = '#fff'; g.fillRect(0, 0, c.width, c.height);
      g.drawImage(img, 0, 0, c.width, c.height);
      const blob = await new Promise(r => c.toBlob(r, 'image/jpeg', .85));
      const dt = new DataTransfer();
      dt.items.add(new File([blob], 'foto.jpg', { type: 'image/jpeg' }));
      input.files = dt.files;
      const previa = input.form.querySelector('.avatar img');
      previa.src = URL.createObjectURL(blob); previa.hidden = false;
    } catch {
      input.value = ''; alert('Não foi possível ler essa imagem.');
    } finally { botao.disabled = false; }
  });
});
