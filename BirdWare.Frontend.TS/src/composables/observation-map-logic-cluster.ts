import * as L from 'leaflet';
import { shallowRef } from 'vue';
import { formatDate } from '@/ts/dateandtime';

import 'leaflet.markercluster/dist/MarkerCluster.css';
import 'leaflet.markercluster/dist/MarkerCluster.Default.css';
import "leaflet.markercluster";

import type { observationType } from '@/types/observationType';
import { Polygon } from 'leaflet';

const initialMap = shallowRef();
const layerControl = shallowRef<L.Control.Layers>(L.control.layers());
const markersOtherPlaces = shallowRef<L.MarkerClusterGroup>(L.markerClusterGroup());
const markersBestPlaces = shallowRef<L.MarkerClusterGroup>(L.markerClusterGroup());

import { type figurKoordinatType } from '@/types/figurKoordinatType';

export function useObservationMapLogicCluster(emitTagCallback: any) {

    function initializeLeaflet() {
        let osm = L.tileLayer('https://tile.openstreetmap.org/{z}/{x}/{y}.png', {
            maxZoom: 14,
            minZoom: 6,
            attribution: '&copy; <a href="http://www.openstreetmap.org/copyright">OpenStreetMap</a>'
        });

        initialMap.value = L.map('map').addLayer(osm);
    }

    function drawPolygon(koordinater: figurKoordinatType[] ) {        
        const coords = koordinater.map(({ latitude, longitude }) =>
            L.latLng(latitude, longitude)
        );
        const polygon = new Polygon(coords);
        layerControl.value.addOverlay(polygon,'Mit Område');
    }

    function addMarkers(observationList: observationType[]) {
        cleanUpMarkersAndClusters();
        let averageCount = calculateAverageCount(observationList);

        for (const [lokalitetId, observationer] of groupObservationsByLokalitet(observationList)) {
            const firstObservation = observationer[0];
            if (firstObservation.latitude && firstObservation.longitude && firstObservation.regionId > 0) {
                const marker = L.circleMarker([firstObservation.latitude, firstObservation.longitude]);
                marker.setStyle({ color: observationer.length > averageCount ? 'green' : 'blue' });
                marker.on('click', function (ev) {
                    whenFeatureClicked(ev, firstObservation.lokalitetNavn);
                });
                marker.bindTooltip(`<b>${firstObservation.lokalitetNavn}</b><br>Observationer: ${observationer.length}</br>Seneste: ${formatDate(firstObservation.dato)} `);
                if (observationer.length > averageCount) {
                    markersBestPlaces.value.addLayer(marker);
                }
                else {
                    markersOtherPlaces.value.addLayer(marker);
                }
            }
        }
        initialMap.value.addLayer(markersOtherPlaces.value);
        initialMap.value.addLayer(markersBestPlaces.value);

        layerControl.value.addOverlay(markersBestPlaces.value, 'Bedste steder');
        layerControl.value.addOverlay(markersOtherPlaces.value, 'Andre steder');
        layerControl.value.addTo(initialMap.value);

        fitBounds();
    }

    function cleanUpMarkersAndClusters() {
        initialMap.value.removeLayer(markersOtherPlaces.value);
        initialMap.value.removeLayer(markersBestPlaces.value);

        layerControl.value.removeLayer(markersOtherPlaces.value);
        layerControl.value.removeLayer(markersBestPlaces.value);

        markersBestPlaces.value = L.markerClusterGroup();
        markersOtherPlaces.value = L.markerClusterGroup();
    }

    function fitBounds() {
        if (markersOtherPlaces && markersBestPlaces && initialMap.value) {
            let layerList: L.Layer[] = [markersBestPlaces.value, markersOtherPlaces.value];
            let featureGroup = new L.FeatureGroup<L.Layer>(layerList);
            let bounds = featureGroup.getBounds();
            if (bounds.isValid()) {
                initialMap.value.fitBounds(bounds, { padding: [100, 100] });
            }
        }
    }

    function groupObservationsByLokalitet(observationer: observationType[]) {
        const grouped = new Map<number, observationType[]>();
        for (const obs of observationer) {
            if (!grouped.has(obs.lokalitetId)) {
                grouped.set(obs.lokalitetId, []);
            }
            grouped.get(obs.lokalitetId)?.push(obs);
        }
        return grouped;
    }

    function calculateAverageCount(observationer: observationType[]) {
        const totalObservations = observationer.length;
        const uniqueLokalitetCount = new Set(observationer.map(obs => obs.lokalitetId)).size;
        return uniqueLokalitetCount > 0 ? (totalObservations / uniqueLokalitetCount) : 0.00;
    }

    function whenFeatureClicked(ev: L.LeafletMouseEvent, lokalitetNavn: string) {
        emitTagCallback(lokalitetNavn);
    }

    return {
        initializeLeaflet,
        drawPolygon,
        addMarkers,
        fitBounds
    };
}