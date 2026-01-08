using Composite.Composite;
using Composite.Action;
var hlavniMenu = new SubMenu("Hlavní menu");

hlavniMenu.Add(new ActionMenuItem("Start"));
hlavniMenu.Add(new ActionMenuItem("Nápověda"));

var nastaveni = new SubMenu("Nastavení");
nastaveni.Add(new ActionMenuItem("Zvuk"));
nastaveni.Add(new ActionMenuItem("Grafika"));

var pokrocile = new SubMenu("Pokročilé");
pokrocile.Add(new ActionMenuItem("Debug mód"));
pokrocile.Add(new ActionMenuItem("Reset dat"));

nastaveni.Add(pokrocile);
hlavniMenu.Add(nastaveni);

hlavniMenu.Show();