<template>
    {{ mode }}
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
import { computed, onMounted, ref, shallowRef } from 'vue';
import { useWindowSize } from '@/composables/windowSize';
import "leaflet/dist/leaflet.css"
import { type figurKoordinatType } from '@/types/figurKoordinatType';
import { UseViteMode } from '@/composables/vitemode';
const { isProduction, mode } = UseViteMode();

// if (isProduction) {
// }

L.Icon.Default.mergeOptions({
    iconRetinaUrl: markerIcon,
    iconUrl: markerIcon,
    shadowUrl: markerShadow
});

declare module 'leaflet' {
    interface Marker {
        KoordinatId: number;
    }
}

const initialMap = shallowRef();
const polygon = shallowRef();

const { isMobile } = useWindowSize();
const mapYPos = ref(70);
const heightExpr = computed(() => 'calc(100vh - ' + Math.round(mapYPos.value) + 'px  - ' + (isMobile.value == true ? '50px' : '20px') + ')');
const koordinater = ref([] as figurKoordinatType[]);

onMounted(() => {
    initializeLeaflet();
    getPolygon();
});

function initializeLeaflet() {
    let osm = L.tileLayer('https://tile.openstreetmap.org/{z}/{x}/{y}.png', {
        maxZoom: 14,
        minZoom: 6,
        attribution: '&copy; <a href="http://www.openstreetmap.org/copyright">OpenStreetMap</a>'
    });

    initialMap.value = L.map('map').addLayer(osm);
}

function getPolygon() {
    api.get('figur/2').then(response => {
        koordinater.value = response.data;
        drawPolygon();
    });
}

function drawPolygon() {
    const coords = koordinater.value.map(({ latitude, longitude }) =>
        L.latLng(latitude, longitude)
    );

    polygon.value = new Polygon(coords).addTo(initialMap.value);

    koordinater.value.forEach((koord: figurKoordinatType) => {
        const marker = L.marker([koord.latitude, koord.longitude], { draggable: true });
        marker.bindTooltip(koord.id.toString())
        marker.on('moveend', markerOnMoveEnd);
        marker.KoordinatId = koord.id;
        marker.addTo(initialMap.value)
    })

    initialMap.value?.setView(coords[0], 9);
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
        drawPolygon();
    });
}
</script>

<style scoped>
.map-wrapper {
    height: v-bind(heightExpr);
    z-index: 0 !important;
}
</style>