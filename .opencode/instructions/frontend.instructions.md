---
description: "Use when creating or editing React components, pages, layouts, CSS, or any file under frontend/src. Covers responsive layout conventions, design system classes, component structure, and naming."
applyTo: "frontend/src/**"
---

# Frontend — Conventions BAM Watchtower

## Layout architecture

Every page is rendered inside `AppLayout` (sidebar + topbar mobile automatiques).
**Ne pas** ajouter de sidebar ou topbar directement dans une page.

Structure d'une page standard :
```jsx
export default function MyPage() {
  return (
    <div className="page-content">
      <div className="page-header">
        <div>
          <h1 className="page-title">Titre</h1>
          <p className="page-subtitle">Sous-titre</p>
        </div>
        <div className="flex items-center gap-2 flex-wrap">
          {/* actions : boutons, badges d'état */}
        </div>
      </div>

      {/* sections */}
      <div className="space-y-4">
        <div className="section-header">
          <h2 className="section-title">Nom de section</h2>
          <button className="btn-ghost text-xs">Action</button>
        </div>
        {/* contenu */}
      </div>
    </div>
  )
}
```

## Classes utilitaires — toujours préférer au CSS inline

| Classe | Usage |
|---|---|
| `page-content` | Wrapper racine de chaque page (padding responsive + max-w-7xl) |
| `page-header` | Flex responsive (colonne mobile, ligne sm+) pour titre + actions |
| `page-title` | `<h1>` de page |
| `page-subtitle` | Sous-titre ou contexte sous le titre |
| `section-header` | Flex row titre + action dans une section |
| `section-title` | `<h2>` de section |
| `card` | Carte glassmorphism dark |
| `card-glow-{cyan,purple,amber,green}` | Carte avec bordure + glow coloré |
| `badge-{cyan,purple,amber,green,red}` | Badge pill coloré |
| `btn-primary` | Bouton action principale (cyan) |
| `btn-ghost` | Bouton secondaire/discret |
| `label` | Libellé uppercase tracking-widest (petits textes descriptifs) |
| `divider` | Séparateur horizontal |
| `progress-bar` + `progress-fill` | Barre de progression |
| `table-scroll` | Wrapper overflow-x scroll pour les tables |
| `stat-value` | Valeur numérique large dans une StatCard |

## Responsive — règles par défaut

- **Mobile first**. Commencer sans breakpoint, ajouter `sm:` et `lg:` si nécessaire.
- Grids de contenu : `grid-cols-1 sm:grid-cols-2 lg:grid-cols-N`
- Ne jamais `hidden` un élément sur mobile sans alternative accessible.
- Le padding de page est géré par `.page-content` — ne pas ajouter de `p-*` sur le wrapper racine d'une page.

## Palette — toujours utiliser les tokens cyber

```
bg-cyber-bg / bg-cyber-surface / bg-cyber-card / bg-cyber-border
text-cyber-text / text-cyber-muted / text-cyber-cyan
shadow-glow-cyan / shadow-glow-purple / shadow-glow-amber / shadow-glow-green
```

Ne jamais coder une couleur hex ou rgb en dur dans le JSX. Utiliser les tokens Tailwind définis dans `tailwind.config.js`.

## Composants existants à réutiliser

| Composant | Props clés |
|---|---|
| `StatCard` | `label, value, unit, trend, trendValue, accent, icon` |
| `TownCard` | `town: { name, season, day, status, wonders[] }` |
| `WonderProgress` | `name, status, dayFound, totalDays` |
| `DataTable` | `columns: [{key, label, render?}], rows` |
| `ActivityFeed` | `events: [{type, time, message, detail}]` |
| `Sidebar` | `isOpen, onClose` (géré par AppLayout) |
| `TopBar` | `onMenuClick` (géré par AppLayout) |
| `RequireAuth` | `children` — redirige vers /login si non connecté |
| `RequireRole` | `roles: string[], children` — affiche 403 si rôle insuffisant |

## Auth — conventions

L'auth est gérée via `AuthContext` (cookie httpOnly côté backend).

```jsx
// Accéder à l'utilisateur courant
const { user, loading, login, logout, register, refreshUser } = useAuth()
// user = null → anonyme, user = { id, email, displayName, roles: [] }

// Vérifier un rôle
import { hasRole, hasAnyRole } from '../contexts/AuthContext'
hasRole(user, 'ADMIN')
hasAnyRole(user, 'EDITOR', 'ADMIN')
```

Rôles disponibles : `'VIEWER'` (défaut inscription), `'EDITOR'`, `'ADMIN'`

Nouveaux composants génériques → `frontend/src/components/`
Composants spécifiques à une page → `frontend/src/pages/<page>/components/`

## Icônes

Utiliser exclusivement `lucide-react`. Taille standard : `size={16}` inline, `size={20}` dans les boutons/topbar.

## Règles diverses

- Pas de `style={{}}` inline sauf cas exceptionnel justifié.
- Pas de classe Tailwind `text-white` — utiliser `text-cyber-text`.
- Pas de fond `bg-black` ou `bg-gray-*` — utiliser `bg-cyber-bg` / `bg-cyber-surface` / `bg-cyber-card`.
- Les routes sont déclarées dans `App.jsx`.
