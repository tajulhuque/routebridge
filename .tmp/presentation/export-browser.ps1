$ErrorActionPreference = 'Stop'
$root = 'C:\Users\Ehsan\routebridge'
$slides = for ($i = 1; $i -le 7; $i++) {
    $bytes = [System.IO.File]::ReadAllBytes("$root\.tmp\presentation\slide-$i.png")
    $data = [Convert]::ToBase64String($bytes)
    $hidden = if ($i -eq 1) { '' } else { ' hidden' }
    "<img class=`"slide`" src=`"data:image/png;base64,$data`" alt=`"RouteBridge introduction, slide $i of 7`"$hidden>"
}
$html = @'
<!doctype html>
<html lang="en">
<head>
<meta charset="utf-8">
<meta name="viewport" content="width=device-width,initial-scale=1">
<title>RouteBridge introduction</title>
<style>
*{box-sizing:border-box}body{margin:0;background:#101820;color:#fff;font:16px system-ui,sans-serif}
main{height:calc(100vh - 64px);display:flex;align-items:center;justify-content:center}
.slide{max-width:100%;max-height:100%;object-fit:contain}.slide[hidden]{display:none}
nav{height:64px;display:flex;align-items:center;justify-content:center;gap:20px}
button{font:inherit;background:#263b4b;color:white;border:1px solid #728492;border-radius:6px;padding:8px 16px;cursor:pointer}
button:disabled{opacity:.4;cursor:default}button:focus-visible{outline:3px solid #73d9df}
:fullscreen main{height:100vh}:fullscreen nav{display:none}
@media print{body{background:white}main{display:block;height:auto}.slide,.slide[hidden]{display:block;width:100%;max-height:none;break-after:page}nav{display:none}@page{size:landscape;margin:0}}
</style>
</head>
<body>
<main aria-label="Presentation slides">
SLIDE_IMAGES
</main>
<nav aria-label="Slide controls">
<button id="previous" type="button">Previous</button>
<span id="counter" aria-live="polite">1 / 7</span>
<button id="next" type="button">Next</button>
<button id="fullscreen" type="button">Fullscreen</button>
</nav>
<script>
const slides=[...document.querySelectorAll('.slide')];let current=0;
const previous=document.getElementById('previous'),next=document.getElementById('next');
function show(index){current=Math.max(0,Math.min(slides.length-1,index));slides.forEach((slide,i)=>slide.hidden=i!==current);document.getElementById('counter').textContent=`${current+1} / ${slides.length}`;previous.disabled=current===0;next.disabled=current===slides.length-1;}
previous.onclick=()=>show(current-1);next.onclick=()=>show(current+1);
async function fullscreen(){try{if(document.fullscreenElement)await document.exitFullscreen();else await document.documentElement.requestFullscreen();}catch{}}
document.getElementById('fullscreen').onclick=fullscreen;
document.addEventListener('keydown',event=>{if(['ArrowRight','PageDown',' '].includes(event.key)){event.preventDefault();show(current+1);}else if(['ArrowLeft','PageUp'].includes(event.key)){event.preventDefault();show(current-1);}else if(event.key==='Home')show(0);else if(event.key==='End')show(slides.length-1);else if(event.key.toLowerCase()==='f')fullscreen();});
show(0);
</script>
</body>
</html>
'@
$html = $html.Replace('SLIDE_IMAGES', ($slides -join "`n"))
[System.IO.File]::WriteAllText("$root\docs\presentation\routebridge-introduction.html", $html, [System.Text.UTF8Encoding]::new($false))
Write-Output 'Exported 7 embedded slides to docs/presentation/routebridge-introduction.html'
