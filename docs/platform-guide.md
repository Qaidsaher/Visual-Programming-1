# Saher Learn — Design System
## Owner-only themes
Students do not see a theme picker. Edit shared/js/theme-config.js to select preset, light/dark mode, font scale, motion, density, and optional color overrides. shared/css/theme.css contains the palettes. The configuration is applied centrally, not stored in localStorage. The projector and fullscreen controls only change the current view.
## Structure
Each lab remains self-contained under labs/lab-XX. Shared base.css provides primitives, design-system.css provides layout and components, theme.css defines tokens, and tailwind.css contains prebuilt utilities. Lab-specific diagrams and scripts stay in the lab.
## Interaction
Lab 01 includes a reference visualizer (new/new versus b=a), clickable event stages and auto-play/pause, animated data flow, existing debugger and quiz, and progress stored locally. These are JavaScript simulations, not a C# runtime.
## Deployment
Static GitHub Pages from main / root, no custom workflow. No CDN required for runtime. Preserve relative links. npm install and npm run build locally only if Tailwind utilities change. The existing prebuilt utilities are retained.
## SEO
Canonical, Open Graph, JSON-LD and sitemap preserved. Change them together when the final domain is active. No SEO or AI ranking guarantee.
## Accessibility
Responsive layout, keyboard focus, reduced motion, semantic headings and controls. Verify in real devices and browser before classroom deployment.
