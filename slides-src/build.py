#!/usr/bin/env python3
"""
Generates the workshop slide decks as self-contained HTML files under docs/slides/.

Each deck is a single HTML file with an inline, dependency-free slide engine
(keyboard + touch navigation, an overview grid, a theme toggle, speaker notes,
and print-to-PDF). No CDN, so the decks work offline on conference Wi-Fi.

Run:  python3 slides-src/build.py
"""
import html
import os
import pathlib

OUT = pathlib.Path(__file__).resolve().parent.parent / "docs" / "slides"
OUT.mkdir(parents=True, exist_ok=True)


# --------------------------------------------------------------------------- #
# Slide renderers                                                             #
# --------------------------------------------------------------------------- #
def _notes(notes):
    return f' data-notes="{html.escape(notes, quote=True)}"' if notes else ""


def title(kicker, t, sub="", meta="", notes=""):
    return f"""<section class="slide slide--title"{_notes(notes)}>
  <div class="kicker">{html.escape(kicker)}</div>
  <h1>{html.escape(t)}</h1>
  {f'<p class="lead">{html.escape(sub)}</p>' if sub else ''}
  {f'<p class="meta">{html.escape(meta)}</p>' if meta else ''}
</section>"""


def section(t, sub="", notes=""):
    return f"""<section class="slide slide--section"{_notes(notes)}>
  <h2 class="section-title">{html.escape(t)}</h2>
  {f'<p class="lead">{html.escape(sub)}</p>' if sub else ''}
</section>"""


def points(head, items, lead="", notes=""):
    lis = "\n".join(f"    <li>{i}</li>" for i in items)  # items may contain inline HTML
    return f"""<section class="slide"{_notes(notes)}>
  <h2>{html.escape(head)}</h2>
  {f'<p class="lead">{lead}</p>' if lead else ''}
  <ul class="bullets">
{lis}
  </ul>
</section>"""


def code(head, lang, source, caption="", notes=""):
    esc = html.escape(source.strip("\n"))
    cap = f'<p class="caption">{caption}</p>' if caption else ""
    return f"""<section class="slide slide--code"{_notes(notes)}>
  <h2>{html.escape(head)}</h2>
  <pre class="code" data-lang="{html.escape(lang)}"><code>{esc}</code></pre>
  {cap}
</section>"""


def table(head, headers, rows, caption="", notes=""):
    th = "".join(f"<th>{h}</th>" for h in headers)
    trs = ""
    for r in rows:
        tds = "".join(f"<td>{c}</td>" for c in r)
        trs += f"<tr>{tds}</tr>"
    cap = f'<p class="caption">{caption}</p>' if caption else ""
    return f"""<section class="slide"{_notes(notes)}>
  <h2>{html.escape(head)}</h2>
  <div class="tablewrap"><table><thead><tr>{th}</tr></thead><tbody>{trs}</tbody></table></div>
  {cap}
</section>"""


def twocol(head, left_title, left_items, right_title, right_items, notes=""):
    ll = "\n".join(f"<li>{i}</li>" for i in left_items)
    rr = "\n".join(f"<li>{i}</li>" for i in right_items)
    return f"""<section class="slide"{_notes(notes)}>
  <h2>{html.escape(head)}</h2>
  <div class="cols">
    <div class="col"><h3>{html.escape(left_title)}</h3><ul class="bullets">{ll}</ul></div>
    <div class="col"><h3>{html.escape(right_title)}</h3><ul class="bullets">{rr}</ul></div>
  </div>
</section>"""


def lab(head, items, checkpoint, notes=""):
    lis = "\n".join(f"<li>{i}</li>" for i in items)
    return f"""<section class="slide slide--lab"{_notes(notes)}>
  <div class="kicker">Lab</div>
  <h2>{html.escape(head)}</h2>
  <ul class="bullets">{lis}</ul>
  <p class="checkpoint">Ends at <code>{html.escape(checkpoint)}</code></p>
</section>"""


# --------------------------------------------------------------------------- #
# Page template                                                               #
# --------------------------------------------------------------------------- #
TEMPLATE = r"""<!doctype html>
<html lang="en">
<head>
<meta charset="utf-8">
<meta name="viewport" content="width=device-width, initial-scale=1, viewport-fit=cover">
<title>%%TITLE%%</title>
<style>
:root{
  --bg:#faf6f1; --surface:#ffffff; --ink:#2b211c; --muted:#6f5f54;
  --accent:#b5651d; --accent2:#3c6e57; --line:#e7dccf;
  --code-bg:#241a13; --code-ink:#f0e6da; --code-key:#e3a866; --code-str:#9ecf9e; --code-com:#8a7d70;
  --shadow:0 10px 40px rgba(60,40,20,.14);
}
:root[data-theme="dark"]{
  --bg:#181310; --surface:#241d18; --ink:#f3ece4; --muted:#b8a494;
  --accent:#e0975a; --accent2:#7bbd9c; --line:#3a2f27;
  --code-bg:#120e0b; --code-ink:#f0e6da; --code-key:#e3a866; --code-str:#9ecf9e; --code-com:#8a7d70;
  --shadow:0 10px 40px rgba(0,0,0,.5);
}
@media (prefers-color-scheme:dark){
  :root:not([data-theme="light"]){
    --bg:#181310; --surface:#241d18; --ink:#f3ece4; --muted:#b8a494;
    --accent:#e0975a; --accent2:#7bbd9c; --line:#3a2f27;
    --code-bg:#120e0b; --code-ink:#f0e6da; --code-key:#e3a866; --code-str:#9ecf9e; --code-com:#8a7d70;
    --shadow:0 10px 40px rgba(0,0,0,.5);
  }
}
*{box-sizing:border-box}
html,body{margin:0;height:100%}
body{
  background:var(--bg); color:var(--ink);
  font:400 clamp(16px,1.9vw,22px)/1.5 -apple-system,BlinkMacSystemFont,"Segoe UI",Roboto,Helvetica,Arial,sans-serif;
  overflow:hidden;
}
.deck{position:fixed;inset:0}
.slide{
  position:absolute;inset:0;display:none;flex-direction:column;justify-content:center;
  padding:clamp(28px,6vw,90px);opacity:0;transition:opacity .25s ease;
}
.slide.active{display:flex;opacity:1}
.slide h1{font-size:clamp(34px,6.2vw,74px);line-height:1.05;margin:.1em 0;letter-spacing:-.02em}
.slide h2{font-size:clamp(26px,4.4vw,50px);line-height:1.1;margin:0 0 .55em;letter-spacing:-.01em}
.slide h3{font-size:clamp(18px,2.4vw,26px);margin:0 0 .4em;color:var(--accent2)}
.kicker{
  text-transform:uppercase;letter-spacing:.18em;font-size:clamp(12px,1.5vw,15px);
  font-weight:700;color:var(--accent);margin-bottom:.6em;
}
.lead{color:var(--muted);font-size:clamp(18px,2.6vw,30px);margin:.2em 0}
.meta{color:var(--muted);margin-top:1.4em;font-size:clamp(14px,1.8vw,20px)}
.slide--title h1{max-width:16ch}
.slide--section{align-items:flex-start}
.section-title{
  font-size:clamp(30px,6vw,66px);border-left:.18em solid var(--accent);
  padding-left:.5em;letter-spacing:-.01em;
}
ul.bullets{margin:.2em 0;padding:0;list-style:none;max-width:36ch}
ul.bullets li{position:relative;padding:.32em 0 .32em 1.3em;border-bottom:1px solid var(--line)}
ul.bullets li:last-child{border-bottom:0}
ul.bullets li::before{content:"";position:absolute;left:.15em;top:.95em;width:.5em;height:.5em;background:var(--accent);border-radius:2px;transform:rotate(45deg)}
.cols{display:grid;grid-template-columns:1fr 1fr;gap:clamp(20px,4vw,54px)}
.col ul.bullets{max-width:none}
.tablewrap{overflow:auto;max-width:100%}
table{border-collapse:collapse;width:100%;font-size:clamp(14px,1.9vw,21px)}
th,td{text-align:left;padding:.5em .7em;border-bottom:1px solid var(--line);vertical-align:top}
th{color:var(--accent);font-weight:700;border-bottom:2px solid var(--line)}
code{font-family:"SF Mono",ui-monospace,"Cascadia Code",Consolas,Menlo,monospace;font-size:.92em}
pre.code{
  background:var(--code-bg);color:var(--code-ink);border-radius:12px;box-shadow:var(--shadow);
  padding:clamp(16px,2.4vw,28px);overflow:auto;max-height:64vh;position:relative;
  font-size:clamp(13px,1.7vw,20px);line-height:1.55;
}
pre.code::before{
  content:attr(data-lang);position:absolute;top:.5em;right:.8em;
  font-size:.62em;letter-spacing:.12em;text-transform:uppercase;color:var(--code-com);
}
pre.code code{color:var(--code-ink);white-space:pre}
.caption{color:var(--muted);font-size:clamp(13px,1.7vw,18px);margin-top:.7em;max-width:52ch}
.slide--lab{background:
  radial-gradient(120% 100% at 100% 0%, color-mix(in srgb,var(--accent) 12%,transparent), transparent 60%);}
.slide--lab .checkpoint{margin-top:1em;color:var(--muted)}
.slide--lab code{background:color-mix(in srgb,var(--accent) 18%,transparent);padding:.1em .5em;border-radius:6px;color:var(--ink)}
/* chrome */
.bar{position:fixed;left:0;bottom:0;height:4px;background:var(--accent);width:0;transition:width .25s;z-index:5}
.hud{position:fixed;bottom:10px;right:16px;font-size:13px;color:var(--muted);z-index:5;user-select:none}
.deck-title{position:fixed;bottom:10px;left:16px;font-size:13px;color:var(--muted);z-index:5;max-width:60vw;white-space:nowrap;overflow:hidden;text-overflow:ellipsis}
.btns{position:fixed;top:12px;right:14px;display:flex;gap:6px;z-index:6}
.btns button{
  background:var(--surface);color:var(--muted);border:1px solid var(--line);border-radius:8px;
  width:34px;height:34px;font-size:15px;cursor:pointer;line-height:1;
}
.btns button:hover{color:var(--accent);border-color:var(--accent)}
/* overview grid */
.overview .deck{overflow:auto;background:var(--bg)}
.overview .slide{
  position:relative;inset:auto;display:flex;opacity:1;transform:scale(1);
  border:1px solid var(--line);border-radius:10px;margin:0;height:22vh;overflow:hidden;cursor:pointer;
  padding:14px 16px;justify-content:center;
}
.overview .slide *{pointer-events:none}
.overview .deck{display:grid;grid-template-columns:repeat(auto-fill,minmax(240px,1fr));gap:14px;padding:16px 16px 60px;position:static;min-height:100%}
.overview .slide h1{font-size:20px}
.overview .slide h2{font-size:16px}
.overview .slide.active{outline:3px solid var(--accent);outline-offset:2px}
.overview pre.code{font-size:9px;max-height:14vh}
.overview .bar,.overview .hud,.overview .deck-title{display:none}
/* speaker notes */
.notes{
  position:fixed;left:0;right:0;bottom:0;background:var(--surface);border-top:2px solid var(--accent);
  padding:14px 18px 20px;max-height:34vh;overflow:auto;box-shadow:var(--shadow);display:none;z-index:7;
  font-size:15px;color:var(--ink)
}
.notes.show{display:block}
.notes b{color:var(--accent);text-transform:uppercase;font-size:11px;letter-spacing:.1em}
.help{
  position:fixed;inset:0;background:color-mix(in srgb,var(--bg) 88%,transparent);z-index:8;
  display:none;align-items:center;justify-content:center;
}
.help.show{display:flex}
.help .card{background:var(--surface);border:1px solid var(--line);border-radius:14px;box-shadow:var(--shadow);padding:26px 30px;max-width:520px}
.help kbd{background:var(--bg);border:1px solid var(--line);border-bottom-width:2px;border-radius:6px;padding:.1em .5em;font-family:inherit;font-size:.9em}
.help table{font-size:15px}
@media print{
  body{overflow:visible}
  .deck{position:static}
  .slide{display:flex !important;opacity:1 !important;position:relative;inset:auto;min-height:100vh;page-break-after:always;break-after:page}
  .btns,.hud,.bar,.deck-title,.notes,.help{display:none !important}
}
</style>
</head>
<body>
<div class="btns">
  <button id="btnTheme" title="Toggle theme (t)">◐</button>
  <button id="btnGrid" title="Overview (g)">▦</button>
  <button id="btnFull" title="Fullscreen (f)">⤢</button>
  <button id="btnHelp" title="Help (?)">?</button>
</div>
<main class="deck" id="deck">
%%SLIDES%%
</main>
<div class="bar" id="bar"></div>
<div class="deck-title">%%TITLE%%</div>
<div class="hud"><span id="cur">1</span> / <span id="tot">1</span></div>
<div class="notes" id="notes"><b>Speaker notes</b><div id="notesText"></div></div>
<div class="help" id="help"><div class="card">
  <h2 style="margin-top:0">Keyboard</h2>
  <table>
    <tr><td><kbd>→</kbd> <kbd>Space</kbd></td><td>Next slide</td></tr>
    <tr><td><kbd>←</kbd></td><td>Previous slide</td></tr>
    <tr><td><kbd>Home</kbd> / <kbd>End</kbd></td><td>First / last</td></tr>
    <tr><td><kbd>g</kbd></td><td>Overview grid</td></tr>
    <tr><td><kbd>s</kbd></td><td>Speaker notes</td></tr>
    <tr><td><kbd>t</kbd></td><td>Light / dark</td></tr>
    <tr><td><kbd>f</kbd></td><td>Fullscreen</td></tr>
    <tr><td><kbd>p</kbd></td><td>Print / save PDF (via browser)</td></tr>
    <tr><td><kbd>?</kbd> <kbd>Esc</kbd></td><td>This help / close</td></tr>
  </table>
  <p style="color:var(--muted);margin-bottom:0">Swipe left/right on touch screens.</p>
</div></div>
<script>
(function(){
  var deck=document.getElementById('deck');
  var slides=[].slice.call(deck.querySelectorAll('.slide'));
  var i=0, overview=false;
  var bar=document.getElementById('bar'), cur=document.getElementById('cur'), tot=document.getElementById('tot');
  var notes=document.getElementById('notes'), notesText=document.getElementById('notesText');
  var help=document.getElementById('help');
  tot.textContent=slides.length;

  function clamp(n){return Math.max(0,Math.min(slides.length-1,n));}
  function render(){
    slides.forEach(function(s,n){s.classList.toggle('active',n===i);});
    cur.textContent=i+1;
    bar.style.width=((i)/(slides.length-1||1)*100)+'%';
    notesText.textContent=slides[i].getAttribute('data-notes')||'— no notes —';
    if(location.hash!=='#'+(i+1)) history.replaceState(null,'','#'+(i+1));
  }
  function go(n){ i=clamp(n); render(); }
  function next(){ go(i+1); }
  function prev(){ go(i-1); }

  function toggleOverview(force){
    overview = (force===undefined)? !overview : force;
    document.body.classList.toggle('overview',overview);
    if(!overview) render();
  }
  function setTheme(t){ document.documentElement.setAttribute('data-theme',t); try{localStorage.setItem('deck-theme',t);}catch(e){} }
  (function(){ try{var t=localStorage.getItem('deck-theme'); if(t) setTheme(t);}catch(e){} })();
  function toggleTheme(){
    var cur=document.documentElement.getAttribute('data-theme');
    var dark = cur? cur==='dark' : matchMedia('(prefers-color-scheme:dark)').matches;
    setTheme(dark?'light':'dark');
  }
  function fullscreen(){ if(!document.fullscreenElement){ (document.documentElement.requestFullscreen||function(){})(); } else { document.exitFullscreen(); } }

  document.addEventListener('keydown',function(e){
    if(e.metaKey||e.ctrlKey||e.altKey) return;
    switch(e.key){
      case 'ArrowRight': case ' ': case 'PageDown': case 'n': e.preventDefault(); overview?toggleOverview(false):next(); break;
      case 'ArrowLeft': case 'PageUp': case 'p': if(e.key==='p'&&!overview){window.print();break;} e.preventDefault(); prev(); break;
      case 'Home': go(0); break;
      case 'End': go(slides.length-1); break;
      case 'g': toggleOverview(); break;
      case 's': notes.classList.toggle('show'); break;
      case 't': toggleTheme(); break;
      case 'f': fullscreen(); break;
      case '?': help.classList.toggle('show'); break;
      case 'Escape': help.classList.remove('show'); toggleOverview(false); break;
    }
  });
  slides.forEach(function(s,n){ s.addEventListener('click',function(){ if(overview){ go(n); toggleOverview(false);} }); });
  document.getElementById('btnGrid').onclick=function(){toggleOverview();};
  document.getElementById('btnTheme').onclick=toggleTheme;
  document.getElementById('btnFull').onclick=fullscreen;
  document.getElementById('btnHelp').onclick=function(){help.classList.toggle('show');};

  var x0=null;
  deck.addEventListener('touchstart',function(e){x0=e.touches[0].clientX;},{passive:true});
  deck.addEventListener('touchend',function(e){
    if(x0===null||overview)return; var dx=e.changedTouches[0].clientX-x0;
    if(Math.abs(dx)>50){ dx<0?next():prev(); } x0=null;
  },{passive:true});

  var h=parseInt((location.hash||'').slice(1),10);
  if(h>=1) i=clamp(h-1);
  render();
})();
</script>
</body>
</html>
"""


def build_deck(filename, page_title, slides):
    html_out = TEMPLATE.replace("%%TITLE%%", html.escape(page_title)).replace(
        "%%SLIDES%%", "\n".join(slides)
    )
    (OUT / filename).write_text(html_out, encoding="utf-8")
    return filename, len(slides)


# --------------------------------------------------------------------------- #
# Deck content                                                                #
# --------------------------------------------------------------------------- #
def deck_welcome():
    s = [
        title("ASP.NET 10 · Minimal APIs",
              "Building Secure & Scalable Minimal APIs",
              "A full-day, hands-on workshop",
              "9:00 AM – 5:00 PM",
              notes="Welcome. Today we build one real API end to end. Introduce yourself; ask who has shipped a Minimal API, who is coming from controllers, who is new to .NET."),
        points("What you'll build",
               ["Browse a public <b>menu</b> — anyone",
                "Place <b>orders</b> — signed-in customers",
                "Run <b>fulfillment</b> — staff (baristas)",
                "By 5 PM: persisted, secured, cached, resilient, tested, and containerized"],
               lead="<b>Roastery</b> — an ordering API for a small coffee roaster",
               notes="One product all day. Every topic has a natural home in this domain — no todo app."),
        table("The day",
              ["Time", "Module"],
              [["9:20", "1 · Fundamentals & the endpoint pipeline"],
               ["10:45", "2 · Data, validation & the shape of a good API"],
               ["1:00", "3 · Identity, tokens & authorization"],
               ["2:30", "4 · Performance, resilience & testing"],
               ["3:45", "5 · Aspire, containers & shipping"]],
              caption="Morning break 10:30 · Lunch 12:00 · Afternoon break 2:15 · Wrap-up 4:40",
              notes="Five modules, each a short demo then a lab. Slides are the map; the code is the material."),
        points("How each module works",
               ["~25 min concept demo — follow along or just watch",
                "~45 min lab — you build it at your own pace",
                "Every lab ends at a git <b>checkpoint</b> tag",
                "Behind? <code>git checkout checkpoint-N</code> and rejoin the group"],
               notes="Nobody is stuck at 2 PM because of a typo at 10 AM."),
        twocol("Two kinds of users",
               "Customer", ["Browse the menu", "Place orders", "View <b>their own</b> orders"],
               "Staff (barista)", ["Everything a customer can", "Manage products", "Advance <b>any</b> order"],
               notes="Seed accounts: sam@example.com / barista@roastery.dev. Passwords in src/README.md."),
        code("The order lifecycle", "text",
             "Pending  ->  Roasting  ->  Ready  ->  PickedUp\n   |\n   +------->  Cancelled\n\nThe API enforces every transition. Illegal moves return 409.",
             notes="This state machine drives Module 2 (rules), Module 4 (the Ready notification)."),
        points("Ground rules",
               ["Ask questions any time — interrupt me",
                "Pair up if you like",
                "The <code>.http</code> files have every request ready to send",
                "Fall back to a checkpoint rather than fall behind"]),
        lab("Environment check",
            ["<code>cd src/00-start</code> then <code>dotnet run</code>",
             "Open <code>https://localhost:7181/health</code> → <b>Healthy</b>",
             "If it works, you're ready. If not, raise a hand now."],
            "let's build", notes="Get everyone green before Module 1 starts."),
    ]
    return build_deck("welcome.html", "Welcome — Minimal API Workshop", s)


def deck_m1():
    s = [
        title("Module 1", "Fundamentals & the Endpoint Pipeline",
              "Route groups · binding · TypedResults · filters · OpenAPI", "9:20 – 10:30 AM",
              notes="Goal: understand everything between CreateBuilder and app.Run()."),
        points("By the end you can",
               ["Explain the builder → services → pipeline → endpoints shape",
                "Organize endpoints with route groups and feature folders",
                "Bind parameters from every source",
                "Return strongly typed results and read the OpenAPI document"]),
        section("Anatomy of Program.cs", "Four parts — every line belongs to one"),
        code("The four parts", "csharp",
             "var builder = WebApplication.CreateBuilder(args);   // 1. builder\n\n"
             "builder.Services.AddOpenApi();                      // 2. services (DI)\n\n"
             "var app = builder.Build();\n\n"
             "app.UseHttpsRedirection();                          // 3. pipeline\n\n"
             "app.MapGet(\"/health\", () => \"Healthy\");            // 4. endpoints\n"
             "app.Run();",
             caption="“Minimal” = fewer abstractions between you and HTTP, not fewer capabilities.",
             notes="Everything ASP.NET Core offers plugs into this same builder and pipeline."),
        table("Coming from controllers",
              ["Controller world", "Minimal API world"],
              [["<code>[Route(\"api/[controller]\")]</code>", "<code>app.MapGroup(\"/api/products\")</code>"],
               ["<code>[HttpGet(\"{id}\")]</code>", "<code>group.MapGet(\"/{id}\", handler)</code>"],
               ["<code>ActionResult&lt;T&gt;</code>", "<code>Results&lt;Ok&lt;T&gt;, NotFound&gt;</code>"],
               ["Action filters", "Endpoint filters"],
               ["<code>[Authorize]</code>", "<code>.RequireAuthorization()</code>"]],
              notes="What was implicit in a controller becomes an explicit choice. That's the point."),
        code("Route groups + feature folders", "csharp",
             "public static RouteGroupBuilder MapProductEndpoints(this IEndpointRouteBuilder app)\n"
             "{\n"
             "    var group = app.MapGroup(\"/api/products\").WithTags(\"Products\");\n\n"
             "    group.MapGet(\"/\", GetProducts).WithName(\"GetProducts\");\n"
             "    group.MapGet(\"/{id:int}\", GetProduct).WithName(\"GetProduct\");\n"
             "    group.MapPost(\"/\", CreateProduct).WithName(\"CreateProduct\");\n"
             "    return group;\n"
             "}",
             caption="Anything applied to the group — a tag, filter, policy, cache — applies to every endpoint in it.",
             notes="This is how Module 3 locks down all staff endpoints in one line."),
        table("Parameter binding",
              ["Source", "How it binds"],
              [["Route <code>/{id}</code>", "Parameter with a matching name"],
               ["Query string", "Simple types not matched by a route value"],
               ["Body", "A complex type on POST / PUT / PATCH"],
               ["Header", "<code>[FromHeader]</code>"],
               ["Services", "Any registered service"],
               ["Special", "<code>HttpContext</code>, <code>CancellationToken</code>, <code>ClaimsPrincipal</code>"]],
              caption="Bind a group of query values into one record with [AsParameters].",
              notes="Binding failure returns 400 before your handler runs; we make that consistent in Module 2."),
        code("TypedResults, not Results", "csharp",
             "static async Task<Results<Ok<ProductDto>, NotFound>> GetProduct(int id, IProductCatalog catalog)\n"
             "{\n"
             "    var product = await catalog.FindAsync(id);\n"
             "    return product is null\n"
             "        ? TypedResults.NotFound()\n"
             "        : TypedResults.Ok(product.ToDto());\n"
             "}",
             caption="The Results<…> union is the contract: compile-time correctness and OpenAPI for free.",
             notes="Return something outside the union → compile error. OpenAPI lists 200 (with schema) and 404."),
        code("Endpoint filters", "csharp",
             "group.AddEndpointFilter(async (context, next) =>\n"
             "{\n"
             "    var sw = Stopwatch.StartNew();\n"
             "    var result = await next(context);\n"
             "    context.HttpContext.Response.Headers[\"X-Elapsed-Ms\"] = sw.ElapsedMilliseconds.ToString();\n"
             "    return result;\n"
             "});",
             caption="Middleware runs outside filters; filters run outside the handler — and see the bound arguments.",
             notes="Filters run after routing and binding, which is what middleware cannot do."),
        code("OpenAPI in .NET 10", "csharp",
             "builder.Services.AddOpenApi();\n"
             "// ...\n"
             "app.MapOpenApi();               // /openapi/v1.json\n"
             "app.MapScalarApiReference();    // /scalar/v1  (browsable UI)",
             caption="Built in — no Swashbuckle. Metadata flows from TypedResults, .WithName, .WithSummary.",
             notes="The lab has you fix a deliberately wrong .Produces and watch the document correct itself."),
        lab("Lab 1 · The Public Menu",
            ["Build <code>/api/products</code> with filters, a single-item GET, and create",
             "Return <code>TypedResults</code>; add a timing endpoint filter",
             "Read the OpenAPI document and fix the planted <code>Produces</code> bug"],
            "checkpoint-1"),
    ]
    return build_deck("module-1.html", "Module 1 — Fundamentals", s)


def deck_m2():
    s = [
        title("Module 2", "Data, Validation & the Shape of a Good API",
              "EF Core · DTOs · validation · ProblemDetails · paging", "10:45 AM – 12:00 PM"),
        points("By the end you can",
               ["Persist the domain with EF Core and SQLite",
                "Separate entities from contracts (DTOs)",
                "Validate input with the .NET 10 built-in support",
                "Return one consistent <code>ProblemDetails</code> error shape",
                "Page a collection without the N+1 trap"]),
        code("The DbContext", "csharp",
             "public class RoasteryDbContext(DbContextOptions<RoasteryDbContext> options)\n"
             "    : DbContext(options)\n"
             "{\n"
             "    public DbSet<Product> Products => Set<Product>();\n"
             "    public DbSet<Order> Orders => Set<Order>();\n"
             "}\n\n"
             "builder.Services.AddDbContext<RoasteryDbContext>(o =>\n"
             "    o.UseSqlite(builder.Configuration.GetConnectionString(\"Roastery\")));",
             notes="One IEntityTypeConfiguration<T> per entity keeps the model readable."),
        points("Migrations — even in a workshop",
               ["<code>dotnet ef migrations add InitialCreate</code>",
                "<code>dotnet ef database update</code>",
                "Apply pending migrations at startup <b>in Development only</b>",
                "<code>EnsureCreated()</code> is a dead end — you can't evolve it"],
               notes="Migrations are the record of how the schema got here."),
        code("Entities are not contracts", "csharp",
             "public record OrderDto(int Id, string Status, decimal Total,\n"
             "                       DateTimeOffset PlacedAt, IReadOnlyList<OrderLineDto> Lines);\n\n"
             "public record CreateOrderRequest(\n"
             "    [property: Required, MinLength(1)] List<OrderLineRequest> Lines);",
             caption="DTOs decouple schema from contract, prevent JSON cycles, and close OWASP API3.",
             notes="A client can't set Total or Status because they're not on the request."),
        code("Validation in .NET 10", "csharp",
             "builder.Services.AddValidation();   // turn it on once\n\n"
             "// annotations on the request record are now enforced;\n"
             "// a failure returns 400 ValidationProblemDetails.\n\n"
             "public record CreateOrderRequest(List<OrderLineRequest> Lines)\n"
             "    : IValidatableObject   // for cross-field rules\n"
             "{ /* ... */ }",
             caption="Forget AddValidation() and the annotations are silently ignored.",
             notes="Validation runs on the handler's parameters, before your code."),
        code("One error shape: ProblemDetails", "csharp",
             "builder.Services.AddProblemDetails();\n"
             "builder.Services.AddExceptionHandler<DomainExceptionHandler>();\n"
             "// ...\n"
             "app.UseExceptionHandler();\n"
             "app.UseStatusCodePages();",
             caption="Binding errors, validation, domain exceptions, unhandled crashes — all application/problem+json.",
             notes="Clients write one error handler for the whole API."),
        code("Paging & projection", "csharp",
             "var query = db.Orders.AsNoTracking()\n"
             "    .Where(o => status == null || o.Status == status)\n"
             "    .OrderByDescending(o => o.PlacedAt);\n\n"
             "var total = await query.CountAsync(ct);\n"
             "var items = await query.Skip((page-1)*size).Take(size)\n"
             "    .Select(o => new OrderSummaryDto(o.Id, o.Status.ToString(), o.Total, o.PlacedAt))\n"
             "    .ToListAsync(ct);",
             caption="Project before you materialize · AsNoTracking for reads · never an unbounded list.",
             notes="Touching order.Lines in a loop is the N+1 trap — Include or project instead."),
        points("Concurrency in one slide",
               ["Two baristas update the same order at once",
                "Add a <code>RowVersion</code> concurrency token",
                "EF throws <code>DbUpdateConcurrencyException</code>",
                "Translate it to a <b>409 Conflict</b>"],
               notes="SQLite needs a small trigger for row versions — that's the stretch goal."),
        lab("Lab 2 · Real Orders in a Real Database",
            ["Swap the in-memory catalog for EF Core — the HTTP contract doesn't change",
             "Place orders with validation and server-side totals",
             "Enforce the lifecycle; illegal transitions return a 409 <code>ProblemDetails</code>"],
            "checkpoint-2"),
    ]
    return build_deck("module-2.html", "Module 2 — Data & Validation", s)


def deck_m3():
    s = [
        title("Module 3", "Identity, Tokens & Authorization",
              "Identity · JWT · policies · resource authz · hardening", "1:00 – 2:15 PM"),
        points("By the end you can",
               ["Add ASP.NET Core Identity with token endpoints",
                "Protect endpoints with JWT bearer authentication",
                "Express permissions as <b>policies</b>, not scattered role checks",
                "Harden against the most common API attacks"]),
        section("Authentication ≠ Authorization", "Who are you? vs. May you do this?"),
        code("Order is not negotiable", "csharp",
             "app.UseAuthentication();   // validate token -> ClaimsPrincipal\n"
             "app.UseAuthorization();    // evaluate policies against it\n"
             "app.MapProductEndpoints(); // endpoints come after both\n\n"
             "// no principal        -> 401 Unauthorized\n"
             "// principal, denied   -> 403 Forbidden",
             notes="A very common bug: UseAuthorization before UseAuthentication."),
        twocol("Two ways to get a token",
               "MapIdentityApi<T>()",
               ["Register / login / refresh for free", "Great default", "Returns a bearer token"],
               "Issue your own JWT",
               ["Control the claims", "Add <code>role</code> + <code>customer_id</code>", "Authz without a DB hit"],
               notes="Roastery uses both: Identity for accounts, a small /token endpoint for claims."),
        code("Validating the token", "csharp",
             "builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)\n"
             "    .AddJwtBearer(o => o.TokenValidationParameters = new()\n"
             "    {\n"
             "        ValidIssuer = jwt.Issuer, ValidAudience = jwt.Audience,\n"
             "        IssuerSigningKey = new SymmetricSecurityKey(keyBytes),\n"
             "        ClockSkew = TimeSpan.FromSeconds(30),\n"
             "    });",
             caption="Signing key lives in user secrets / env — never appsettings.json. HS256 needs ≥ 32 bytes.",
             notes="A short key throws at token creation with a confusing message."),
        code("Authorization as policy", "csharp",
             "builder.Services.AddAuthorizationBuilder()\n"
             "    .AddPolicy(\"Staff\", p => p.RequireRole(\"Staff\"))\n"
             "    .AddPolicy(\"OwnsOrder\", p => p.AddRequirements(new OwnsOrderRequirement()));\n\n"
             "var staff = products.MapGroup(\"/\").RequireAuthorization(\"Staff\");\n"
             "staff.MapPost(\"/\", CreateProduct);   // and PUT, DELETE",
             caption="Policy on the group → new endpoints are protected by default. Fail safe.",
             notes="Per-endpoint means new endpoints are open by default — the wrong default."),
        code("Resource-based authorization", "csharp",
             "protected override Task HandleRequirementAsync(\n"
             "    AuthorizationHandlerContext ctx, OwnsOrderRequirement req, Order order)\n"
             "{\n"
             "    if (ctx.User.IsInRole(\"Staff\") ||\n"
             "        ctx.User.FindFirstValue(\"customer_id\") == order.CustomerId.ToString())\n"
             "        ctx.Succeed(req);\n"
             "    return Task.CompletedTask;\n"
             "}",
             caption="Return 404 (not 403) for another customer's order — a 403 confirms it exists.",
             notes="“A customer sees only their own orders” isn't a role check — it depends on the resource."),
        points("Never trust the body for identity",
               ["Read the customer from the <b>token</b>, not the request",
                "<code>user.FindFirstValue(\"customer_id\")</code>",
                "A <code>customerId</code> in the body = order as someone else",
                "This is <b>OWASP API1</b> — the most common API vuln"],
               notes="Broken Object Level Authorization. The fix is to refuse to read who-you-are from what-you-sent."),
        table("Hardening quick hits",
              ["Concern", "What you add"],
              [["Brute force on login", "Rate limiter, fixed window on <code>/api/auth/*</code>"],
               ["Abuse elsewhere", "Global sliding-window limiter"],
               ["Cross-origin calls", "CORS with an explicit origin list"],
               ["Transport", "HTTPS redirection + HSTS"],
               ["Response headers", "nosniff, Referrer-Policy, remove Server"]],
              notes="Each is a few lines. The lab adds all of them."),
        lab("Lab 3 · Customers and Baristas",
            ["Issue JWTs with role and <code>customer_id</code> claims",
             "Lock products to Staff; orders to the authenticated customer",
             "Verify: 401 · 403 · 404-not-403 · 429 all behave"],
            "checkpoint-3"),
    ]
    return build_deck("module-3.html", "Module 3 — Security", s)


def deck_m4():
    s = [
        title("Module 4", "Performance, Resilience & Testing",
              "caching · background work · resilience · health · tests", "2:30 – 3:45 PM"),
        points("By the end you can",
               ["Cache safely at two layers",
                "Move slow work off the request path",
                "Make outbound calls resilient",
                "Add health checks and OpenTelemetry",
                "Test the real pipeline — including auth"]),
        table("Where the time goes",
              ["Version", "Elapsed"],
              [["Tracking query, entities, mapped in memory", "~9 ms"],
               ["AsNoTracking + projection (Module 2)", "~3 ms"],
               ["Output cached", "&lt; 1 ms"]],
              caption="Measure first. Caching is what you reach for after the query is already good.",
              notes="Same HTTP contract for the first two rows — the difference is what EF is asked to do."),
        code("Output caching — cache the response", "csharp",
             "builder.Services.AddOutputCache(o => o.AddPolicy(\"Products\", p => p\n"
             "    .Expire(TimeSpan.FromMinutes(5)).SetVaryByQuery(\"roast\",\"inStock\").Tag(\"products\")));\n"
             "// ...\n"
             "products.CacheOutput(\"Products\");\n"
             "await cache.EvictByTagAsync(\"products\", ct);   // when a product changes",
             caption="Authenticated responses are never cached — that's the right default.",
             notes="Caching a customer's order list and serving it to another customer ends careers."),
        code("HybridCache — cache the data", "csharp",
             "builder.Services.AddHybridCache();\n\n"
             "var product = await cache.GetOrCreateAsync($\"product:{id}\",\n"
             "    async ct => await db.Products.AsNoTracking().FirstOrDefaultAsync(p => p.Id == id, ct),\n"
             "    tags: [\"products\"], cancellationToken: ct);",
             caption="In-process L1 (+ optional L2), with stampede protection. Used for pricing inside a handler.",
             notes="Output cache for whole public responses; HybridCache for lookups inside authenticated handlers."),
        code("Move slow work off the request", "csharp",
             "builder.Services.AddSingleton(Channel.CreateBounded<OrderReadyMessage>(100));\n"
             "builder.Services.AddHostedService<OrderReadyNotifier>();\n\n"
             "// in the status handler, when the order becomes Ready:\n"
             "await channel.Writer.WriteAsync(new OrderReadyMessage(order.Id, email), ct);",
             caption="A Channel + BackgroundService. Wrap each message in try/catch — an escape stops the host.",
             notes="The barista pressing Ready shouldn't wait on an email provider."),
        code("Outbound resilience — one line", "csharp",
             "builder.Services.AddHttpClient<PaymentClient>(c => c.BaseAddress = new(paymentsUrl))\n"
             "    .AddStandardResilienceHandler();\n\n"
             "// retry (backoff+jitter) · circuit breaker · timeout · rate limiter",
             caption="The fake payment provider fails ~30% on purpose. Every retry is a span you'll see in Aspire.",
             notes="Retry = transient blips; breaker = a dependency that's down; timeout = one that hangs."),
        points("Testing the real thing",
               ["<code>WebApplicationFactory&lt;Program&gt;</code> boots the full app in memory",
                "Tests go through <b>HTTP</b>, like real clients",
                "Swap SQLite to an in-memory connection",
                "A test auth handler acts as Staff or Customer",
                "The Module 3 policies run <b>unchanged</b>"],
               notes="A test that calls a handler method directly skips binding, validation, filters, and authz."),
        code("Test authentication handler", "csharp",
             "// X-Test-User: \"staff\"  or  \"customer:1\"\n"
             "var claims = new List<Claim> { new(ClaimTypes.Name, spec) };\n"
             "if (spec == \"staff\") claims.Add(new(ClaimTypes.Role, \"Staff\"));\n"
             "else claims.Add(new(\"customer_id\", spec.Split(':')[1]));\n"
             "return AuthenticateResult.Success(new(new ClaimsPrincipal(id), Scheme));",
             caption="Real JWTs aren't needed in tests — the header describes the identity; the policies do the rest.",
             notes="Four tests: anonymous menu read, customer can't change status, staff can, illegal → 409."),
        lab("Lab 4 · Fast, Resilient & Proven",
            ["Output + hybrid caching with tag eviction",
             "Background notifier · resilient payment client · health checks · OpenTelemetry",
             "Four integration tests — <code>dotnet test</code> stays green"],
            "checkpoint-4"),
    ]
    return build_deck("module-4.html", "Module 4 — Production Readiness", s)


def deck_m5():
    s = [
        title("Module 5", "Aspire, Containers & Shipping",
              "AppHost · dashboard · containers · versioning", "3:45 – 4:40 PM"),
        points("By the end you can",
               ["Orchestrate the API and its dependencies locally with Aspire",
                "See the day's telemetry in the dashboard",
                "Build a container image with no Dockerfile",
                "Version the API before the first client"]),
        points("What Aspire is — and is not",
               ["<b>Is:</b> local orchestration, service discovery, a dashboard",
                "<b>Is not:</b> a deployment target",
                "It produces a manifest that tools like <code>azd</code> deploy",
                "Aspire itself runs on your laptop"],
               notes="Local dev-time composition. The manifest is the bridge to real infrastructure."),
        code("The AppHost", "csharp",
             "var builder = DistributedApplication.CreateBuilder(args);\n\n"
             "var payments = builder.AddProject<Projects.Roastery_Payments>(\"payments\");\n\n"
             "builder.AddProject<Projects.Roastery_Api>(\"api\")\n"
             "       .WithReference(payments)\n"
             "       .WithExternalHttpEndpoints();\n\n"
             "builder.Build().Run();",
             caption="WithReference injects the payment address; service discovery resolves https://payments.",
             notes="The hard-coded localhost:7281 from Lab 4 goes away."),
        code("ServiceDefaults", "csharp",
             "builder.AddServiceDefaults();   // OTel, health, discovery, resilience\n"
             "// ...\n"
             "app.MapDefaultEndpoints();      // /health and /alive",
             caption="One extension every service calls. The OTel + health code from Lab 4 moves here.",
             notes="You wrote it by hand in Module 4 so you'd know what the template does."),
        points("The dashboard payoff",
               ["Place an order → open <b>Traces</b>",
                "The EF queries, the call to <code>payments</code>, the retry spans",
                "The <code>OrderReadyNotifier</code> log, correlated by trace id",
                "Nothing added to make this visible — it was already there"],
               notes="This is the reward for the instrumentation in Module 4."),
        code("A container image — no Dockerfile", "bash",
             "dotnet publish src/Roastery.Api -c Release \\\n"
             "    --os linux --arch x64 /t:PublishContainer\n\n"
             "# base image, non-root user, port 8080 — all chosen for you\n"
             "docker run -p 8080:8080 -e Jwt__SigningKey=$KEY roastery-api",
             caption="Double-underscore env vars map to config sections. Same code, laptop → container → cloud.",
             notes="Everything is overridable with an MSBuild property; no Dockerfile to maintain."),
        code("Version before the first client", "csharp",
             "builder.Services.AddApiVersioning(o =>\n"
             "{\n"
             "    o.DefaultApiVersion = new ApiVersion(1);\n"
             "    o.ReportApiVersions = true;\n"
             "});\n\n"
             "var v1 = app.MapGroup(\"/api/v{version:apiVersion}\")\n"
             "            .WithApiVersionSet(versions).MapToApiVersion(1);\n"
             "v1.MapProductEndpoints();",
             caption="URLs become /api/v1/…; a v2 endpoint lives beside v1 with no change to v1's code.",
             notes="Add versioning before a client depends on you — when it costs nothing."),
        table("The deployment landscape",
              ["Target", "How"],
              [["Azure Container Apps", "<code>azd up</code> from the Aspire manifest"],
               ["Kubernetes", "Aspire manifest → manifests / Helm"],
               ["Any container host", "The image + environment variables"]],
              caption="The instructor plays a recorded azd up — conference Wi-Fi has ended more demos than bad code.",
              notes="The env-var config pattern is what makes all three work."),
        lab("Lab 5 · Run It Like Production",
            ["Add the AppHost + ServiceDefaults; move OTel/health into defaults",
             "Find the order's trace, retry spans, and notifier log in the dashboard",
             "Build the container image and version the API as v1 + v2"],
            "checkpoint-5"),
        title("Wrap-up", "You built Roastery.",
              "Architecture review · retrospective · where to go next", "4:40 – 5:00 PM",
              notes="Walk the finished Program.cs top to bottom and name every decision. One change each attendee will make Monday."),
    ]
    return build_deck("module-5.html", "Module 5 — Shipping", s)


def main():
    built = [
        deck_welcome(),
        deck_m1(), deck_m2(), deck_m3(), deck_m4(), deck_m5(),
    ]
    for name, n in built:
        print(f"  {name:20} {n} slides")
    print(f"Wrote {len(built)} decks to {OUT}")


if __name__ == "__main__":
    main()
