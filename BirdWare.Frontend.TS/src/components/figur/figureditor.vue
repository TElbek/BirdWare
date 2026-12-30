<template>
    <tw-text-sizeable>{{ route.meta.title }}</tw-text-sizeable>
    <figur-selection></figur-selection>
    <div ref="map-wrapper-ref" class="map-wrapper">
        <div class="rounded border border-gray-300 h-full" id="map">
        </div>
    </div>
</template>

<script setup lang="ts">
import api from '@/api';
import * as L from 'leaflet';
import { Polygon } from 'leaflet';
import markerIcon from '@/assets/marker-icon.png';
import markerShadow from '@/assets/marker-shadow.png';
import { computed, onMounted, ref, shallowRef, watch } from 'vue';
import { useWindowSize } from '@/composables/windowSize';
import "leaflet/dist/leaflet.css"
import { type figurKoordinatType } from '@/types/figurKoordinatType';
import FigurSelection from './figur-selection.vue';
import { storeToRefs } from 'pinia';
import { useFigurSelectionStore } from '@/stores/figur-selection-store';
import { UseViteMode } from '@/composables/vitemode';
import { useDebounce } from '@/composables/debounce';
import { useRoute } from 'vue-router';

const route = useRoute();
const figurSelectionStore = useFigurSelectionStore();
const { selectedTag } = storeToRefs(figurSelectionStore)
const { isProduction } = UseViteMode();
const { debounce } = useDebounce();
const debounceWindowEventHandler = debounce(() => windowEventHandler(), 500);
const { windowHeight, windowWidth, isMobile } = useWindowSize();

const polygonFeatureGroup = new L.FeatureGroup();

if (isProduction.value) {
    L.Icon.Default.mergeOptions({
        iconRetinaUrl: markerIcon,
        iconUrl: markerIcon,
        shadowUrl: markerShadow
    });
}

declare module 'leaflet' {
    interface Marker {
        KoordinatId: number;
    }
}

const initialMap = shallowRef();
const polygon = shallowRef();

const mapYPos = ref(70);
const heightExpr = computed(() => 'calc(100vh - ' + Math.round(mapYPos.value) + 'px  - ' + (isMobile.value == true ? '100px' : '100px') + ')');
const koordinater = ref([] as figurKoordinatType[]);

onMounted(() => {
    initializeLeaflet();
    getFigur();
});

function initializeLeaflet() {
    let osm = L.tileLayer('https://tile.openstreetmap.org/{z}/{x}/{y}.png', {
        maxZoom: 14,
        minZoom: 6,
        attribution: '&copy; <a href="http://www.openstreetmap.org/copyright">OpenStreetMap</a>'
    });

    initialMap.value = L.map('map').addLayer(osm);
}

function getFigur() {
    api.get('figur/' + figurSelectionStore.selectedTag?.id).then(response => {
        koordinater.value = response.data;
        tegnFigur();
    });
}

function tegnFigur() {

    polygonFeatureGroup.clearLayers();

    const coords = koordinater.value.map(({ latitude, longitude }) =>
        L.latLng(latitude, longitude)
    );

    polygon.value = new Polygon(coords).addTo(polygonFeatureGroup);

    koordinater.value.forEach((koord: figurKoordinatType) => {
        const marker = L.marker([koord.latitude, koord.longitude], { draggable: true });
        marker.bindTooltip(koord.id.toString())
        marker.on('moveend', markerOnMoveEnd);
        marker.KoordinatId = koord.id;
        marker.addTo(polygonFeatureGroup);
    })

    polygonFeatureGroup.addTo(initialMap.value);
    fitBounds();
}

function fitBounds() {
    let bounds = polygonFeatureGroup.getBounds();
    if (bounds.isValid()) {
        initialMap.value.fitBounds(bounds, { padding: [40, 40] });
    }
}

function markerOnMoveEnd(e: L.LeafletEvent) {
    const marker = (e.target as L.Marker);
    let koordinat = koordinater.value.find((item) => item.id == marker.KoordinatId);
    koordinat!.latitude = marker.getLatLng().lat;
    koordinat!.longitude = marker.getLatLng().lng;
    opdaterFigurKoordinat(koordinat!);
}

function opdaterFigurKoordinat(koordinat: figurKoordinatType) {
    api.post('figurkoordinat/opdater', koordinat).then(() => {
        initialMap.value.removeLayer(polygon.value);
        tegnFigur();
    });
}

function windowEventHandler() {
    fitBounds();
}

watch(selectedTag, () => {
    if (selectedTag.value) {
        getFigur();
    }
});

watch([windowHeight, windowWidth, isMobile], () => {
    debounceWindowEventHandler();
});
</script>

<style scoped>
.map-wrapper {
    height: v-bind(heightExpr);
    z-index: 0 !important;
}
</style>