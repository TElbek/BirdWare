import 'vue-multiselect/dist/vue-multiselect.css';
import "leaflet/dist/leaflet.css"
import '@/assets/css/main.css';

import { createApp, defineAsyncComponent } from 'vue'
import { createPinia } from 'pinia'

import App from './App.vue'
import router from './router'

import piniaPluginPersistedState from "pinia-plugin-persistedstate"
import { useAuthenticateStore } from './stores/authenticate';

const pinia = createPinia();
pinia.use(piniaPluginPersistedState);

const app = createApp(App)

registerComponents();
registerTailWindComponents();

app.use(pinia)

const auth = useAuthenticateStore()
await auth.checkAuth()

app.use(router)

app.directive('focus', {
  mounted(el) {
    el.focus()
  }
});

app.directive('focus-condition', {
  mounted(el, binding) {
    if (binding.value == true) {
      el.focus()
    }
  }
});

app.mount('#app');

function registerComponents() {
    app.component('art-navn', defineAsyncComponent(() => import('./components/main/artNavn.vue')));
    app.component('fugletur-dato', defineAsyncComponent(() => import('./components/main/fugleturdato.vue')));
    app.component('show-more-ui', defineAsyncComponent(() => import('./components/main/show-more-ui.vue')));
}

function registerTailWindComponents() {
    app.component('tw-action-bar', defineAsyncComponent(() => import('./components/main/tailwind/tw-action-bar.vue')));
    app.component('tw-badge', defineAsyncComponent(() => import('./components/main/tailwind/tw-badge.vue')));
    app.component('tw-badge-simple', defineAsyncComponent(() => import('./components/main/tailwind/tw-badge-simple.vue')));
    app.component('tw-button', defineAsyncComponent(() => import('./components/main/tailwind/tw-button.vue')));
    app.component('tw-button-dropdown', defineAsyncComponent(() => import('./components/main/tailwind/tw-button-dropdown.vue')));
    app.component('tw-button-responsive', defineAsyncComponent(() => import('./components/main/tailwind/tw-button-responsive.vue')));
    app.component('tw-button-group', defineAsyncComponent(() => import('./components/main/tailwind/tw-button-group.vue')));
    app.component('tw-card', defineAsyncComponent(() => import('./components/main/tailwind/tw-card.vue')));
    app.component('tw-card-header', defineAsyncComponent(() => import('./components/main/tailwind/tw-card-header.vue')));
    app.component('tw-card-header-slot', defineAsyncComponent(() => import('./components/main/tailwind/tw-card-header-slot.vue')));
    app.component('tw-flex', defineAsyncComponent(() => import('./components/main/tailwind/tw-flex.vue')));
    app.component('tw-grid-cols-generic', defineAsyncComponent(() => import('./components/main/tailwind/tw-grid-cols-generic.vue')));
    app.component('tw-input', defineAsyncComponent(() => import('./components/main/tailwind/tw-input.vue')));
    app.component('tw-input-select', defineAsyncComponent(() => import('./components/main/tailwind/tw-input-select.vue')));
    app.component('tw-label', defineAsyncComponent(() => import('./components/main/tailwind/tw-label.vue')));
    app.component('tw-show-lg', defineAsyncComponent(() => import('./components/main/tailwind/tw-show-lg.vue')));
    app.component('tw-show-md', defineAsyncComponent(() => import('./components/main/tailwind/tw-show-md.vue')));
    app.component('tw-text-sizeable', defineAsyncComponent(() => import('./components/main/tailwind/tw-text-sizeable.vue')));
}