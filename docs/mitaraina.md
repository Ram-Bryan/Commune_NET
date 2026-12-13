Voila les choses qui ne vont pas et que tu dois corrige dans ce projet:

- creer le CRUD de typeActe. De la DB au CRUD en entier

Dans liste d'actes fait:
Le tableau n est pas rempli, il n y a que id, type et montant qui sont remplis. Les autres colonnes sont vides. Cette remarques aussi se fait sur la plupart des tableaux dans ce projets, il y a des coloness vides.

- Dans saisie d'acte: type acte est un drop down list, Commune est un autocomplete, personne deandeuse est en autocomplete, Logement est un dropwdownlist NULABLE, montant est set visible false le montant est deduit des calcul selon le type d acte qu on demande ce n est pas la user qui le rempli, etat est setvisbiebl false, idacte precendent est un dropdownlist, les 3 dernier: originalpresente   NUMBER(1),
  copiepresentee     NUMBER(1),
  signatairepresent  NUMBER(1), sont des boolean, regarde comement le framework fait les boolean: checkmark etc,..
iduser est invisble aussi
La familles sont les IDs des personnes ? Dans ce cas il faut les avoir en autocomplete. 


Lis toujours le proejt de reference pour savoir les solutions de certaines choses (dropdwon, autocomplete,..)

Liste personne a le probelme des tableau non complete, commune aussi, fokontany aussi logement aussi

Dans saisie de personnes: 
sexe est un dropdown, pere est mere sont en autocomplete, date de deces peut etre null. 


Je veux avoir des genre de inc/ pour pouvoir afficher les details de qqchoses. Par exmpele les ace d une personne etc,.... Lis docs/java/det pour savoir ce dont je parle. Donc on aura un genre de inc/ pour C# pour les pages, qui include dans la page detail les infos necessarie pour l objets (regarde porojet,md pour savoir qui implemetn ou incude quoi et quel edetails doti on avoir dans detail). Encore une fois, meme syntaxe et utilise le framework

Pour Fokontany saisie, commune en autocomplete
Pour ogment saisie, fokotany en autocomplete

ODonc pour un personne on aura meme les detials de demanndemgent, des patie ihstorique. LIs bien projet.md our voi toutes la spec demande dans les detial.
ON doit aussi avoir le truc de viser la. Je crois que dans facture (dans det docs) il y a  viser. je veux aussi avoir ca. genre quand on cree un acte, on vise d'abord et l etat change. Lis bien le truc. Voila tout le truc enft. et lis bien les spec.

# Pour plus tard: 

a ne pas faire maitnenat: creation de commune dans saisie, on a une carte en bas, et on poite les marquer pour dire les poitns du truc et on rempli le cadrage pour dire que c est ca le preriemrtre de la commne. Mettre "Vous devez remplir le periemetre" erreur pour dire que le cycle doit se refereme cad clique sur la fin est le debut. meme chose pour fokontany.  Aussi pour saisie de logemeent on aura, une carte et on point 1 seul amrqueur pour dire ue c est la le truc.




Explque moi ensutie comemtn foncitonne les perosnnes concernes dans la saise d acte ca je ne compreds pas tres bien. Genre pk y a  plusieur lignes