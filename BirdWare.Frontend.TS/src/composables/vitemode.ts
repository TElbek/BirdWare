import { computed } from "vue";

export function UseViteMode() {
    const isDevelopment = computed(() => import.meta.env.MODE == 'development');
    const isProduction = computed(() => import.meta.env.MODE == 'production');
    const mode = import.meta.env.MODE;

    return { isDevelopment, isProduction, mode }
}