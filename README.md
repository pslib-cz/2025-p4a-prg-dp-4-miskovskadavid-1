Na základě požadavků byl identifikován a implementován návrhový **vzor Composite**.
Tento vzor je ideální pro situace, kdy potřebujeme reprezentovat hierarchie část-celek. 
Umožňuje klientům přistupovat k jednotlivým objektům i k jejich složeninám (kompozicím) stejným způsobem.

**Popis implementace**
skládá se tří částí:
1.	Component (MenuItem)
   -  Abstraktní předek definující společné vlastnosti (např. Name) a kontrakt (Show).
   -  Zajišťuje polymorfismus pro celý strom menu.

3.	Leaf (ActionMenuItem)
   - Představuje koncovou položku menu (list stromu).
   - Nemá žádné podřízené prvky.
   - Jeho metoda Show pouze vypíše název položky s příslušným odsazením.

5.	Composite (SubMenu)
   - Představuje uzel, který může obsahovat další prvky (MenuItem).
   - Obsahuje list (seznam) potomků.
   - Metoda Show vypíše svůj název a následně rekurzivně zavolá Show na všechny své podřízené prvky.
