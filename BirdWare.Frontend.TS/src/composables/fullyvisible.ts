import type { Directive } from 'vue'

export function useFullyVisible() {

    const observers = new WeakMap<HTMLElement, IntersectionObserver>()
    const breakpoint = 0.25

    const vFullyVisible: Directive<HTMLElement> = {
        mounted(el) {
            const observer = new IntersectionObserver(([entry]) => {
                el.style.visibility =
                    entry.isIntersecting && entry.intersectionRatio >= breakpoint ? '' : 'hidden'
            }, { threshold: breakpoint })

            observers.set(el, observer)
            observer.observe(el)
        },
        unmounted(el) {
            observers.get(el)?.disconnect()
            observers.delete(el)
        }
    }
    return { vFullyVisible }
}