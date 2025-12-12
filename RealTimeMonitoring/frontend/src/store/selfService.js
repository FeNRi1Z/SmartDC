import { defineStore } from 'pinia';
import api from '../api/axios';
import apiSelfService from '../api/axiosSelfService';

import { ElMessage } from 'element-plus';

export const useSelfServiceStore = defineStore('selfServiceStore', {
  state: () => ({
    clients: [],

    events: [],
    loadingEvents: false,
    errorEvents: null,
    eventFilter: {
      active: false,
      searchKeyword: '',
      serviceType: [],
      room: [],
      floor: [],
      dateTimeRange: null,
      status: [],
    },

    rooms: [],
    serviceTypeOptions: [
      {
        type_name: 'Bandwidth (Mbps)',
        value: 'a8924b9c-bb12-4574-be67-ed12be6f30e3',
        unit: 'Mbps',
      },
      {
        type_name: 'Bandwidth (Gbps)',
        value: '6df02677-1f2d-429e-864d-50cd4a91ca51',
        unit: 'Gbps',
      },
      {
        type_name: 'Colocation (KVA)',
        value: 'd70ac9fb-4fdf-4329-aa5b-1006040ebd71',
        unit: 'KVA',
      },
    ],
    eventStatusOptions: [
      'Pending',
      'Canceled',
      'NotApproved',
      'InProgress',
      'Success',
      'Unsuccess',
    ],

    packages: {
      bandwidth_package: [],
      current_draw_cap_package: [],
      service_types: [],
    },

    racks: [],
    rackFilter: {
      active: false,
      searchKeyword: '',
      room: [],
      floor: [],
      bandwidth_package: [],
      colocation_package: [],
      service_type: [],
    },
  }),
  getters: {
    filteredEventData(state) {
      const list = Array.isArray(state.events) ? [...state.events] : [];
      const f = state.eventFilter;

      if (list.length === 0) return [];

      // Search text
      if (f.searchKeyword?.trim()) {
        const kw = f.searchKeyword.toLowerCase();
        list.splice(
          0,
          list.length,
          ...list.filter((row) =>
            Object.values(row).some((v) =>
              String(v).toLowerCase().includes(kw),
            ),
          ),
        );
      }

      if (f.serviceType?.length > 0) {
        list.splice(
          0,
          list.length,
          ...list.filter((r) => f.serviceType.includes(r.service_type)),
        );
      }

      if (f.room?.length > 0) {
        list.splice(
          0,
          list.length,
          ...list.filter((r) => f.room.includes(r.room)),
        );
      }

      if (f.floor?.length > 0) {
        list.splice(
          0,
          list.length,
          ...list.filter((r) => f.floor.includes(r.floor)),
        );
      }

      if (f.dateTimeRange?.length === 2) {
        const [start, end] = f.dateTimeRange.map((d) => new Date(d).getTime());
        list.splice(
          0,
          list.length,
          ...list.filter((r) => {
            const t = new Date(r.timestamp).getTime();
            return t >= start && t <= end;
          }),
        );
      }

      if (f.status?.length > 0) {
        list.splice(
          0,
          list.length,
          ...list.filter((r) => f.status.includes(r.status)),
        );
      }

      return list;
    },
    roomOptions(state) {
      if (!Array.isArray(state.rooms) || state.rooms.length === 0) return [];
      return state.rooms.map((item) => ({
        id: item.id,
        room_name: item.name,
        floor: item.more_data,
      }));
    },
    floorOptions(state) {
      if (!Array.isArray(state.rooms) || state.rooms.length === 0) return [];
      const floors = state.rooms.map((r) => r.more_data).filter((f) => !!f);
      return [...new Set(floors)];
    },
    clientOptions(state) {
      if (!Array.isArray(state.clients) || state.clients.length === 0)
        return [];
      return state.clients.map((c) => ({
        id: c.id,
        username: c.username,
        name: c.fullName,
        email: c.email,
        address: c.address,
        phone: c.phone,
      }));
    },
    filteredRackData(state) {
      let list = Array.isArray(state.racks) ? [...state.racks] : [];
      const f = state.rackFilter;

      if (list.length === 0) return [];

      // ✅ 1) SEARCH (รองรับ nested package)
      if (f.searchKeyword?.trim()) {
        const kw = f.searchKeyword.toLowerCase();

        list = list.filter((row) => {
          const searchableText = [
            row.rack_name,
            row.room_name,
            row.floor,
            row.client_name,

            // ✅ Bandwidth
            row.bandwidth_package?.package_name,
            row.bandwidth_package?.package_value,
            row.bandwidth_package?.service_type_name,
            row.bandwidth_package?.service_type_unit,
            row.bandwidth_package?.package_price,

            // ✅ Colocation
            row.colocation_package?.package_name,
            row.colocation_package?.package_value,
            row.colocation_package?.service_type_name,
            row.colocation_package?.service_type_unit,
            row.colocation_package?.package_price,
          ]
            .filter(Boolean)
            .join(' ')
            .toLowerCase();

          return searchableText.includes(kw);
        });
      }

      // ✅ 2) Room Filter
      if (f.room?.length > 0) {
        list = list.filter((r) => f.room.includes(r.room_name));
      }

      // ✅ 3) Floor Filter
      if (f.floor?.length > 0) {
        list = list.filter((r) => f.floor.includes(r.floor));
      }

      // ✅ 4) Bandwidth Package Filter (filter by package_name)
      if (f.bandwidth_package?.length > 0) {
        list = list.filter((r) =>
          f.bandwidth_package.includes(r.bandwidth_package?.package_name),
        );
      }

      // ✅ 5) Colocation Package Filter
      if (f.colocation_package?.length > 0) {
        list = list.filter((r) =>
          f.colocation_package.includes(r.colocation_package?.package_name),
        );
      }

      // ✅ 6) Service Type Filter (ทั้ง bandwidth + colocation)
      if (f.service_type?.length > 0) {
        list = list.filter((r) => {
          const bwTypeId = r.bandwidth_package?.service_type_id;
          const coloTypeId = r.colocation_package?.service_type_id;

          return (
            f.service_type.includes(bwTypeId) ||
            f.service_type.includes(coloTypeId)
          );
        });
      }

      return list;
    },
    groupedBandwidthPackageOptions() {
      if (!Array.isArray(this.packages.bandwidth_package)) return [];

      const groups = {};

      this.packages.bandwidth_package.forEach((pkg) => {
        const unit = pkg.service_type_?.unit || 'Unknown';

        if (!groups[unit]) {
          groups[unit] = {
            label: `Bandwidth (${unit})`,
            options: [],
          };
        }

        groups[unit].options.push({
          label: pkg.package_name,
          value: pkg.package_name,
          id: pkg.id,
          unit: unit,
        });
      });

      return Object.values(groups);
    },
  },
  actions: {
    async fetchRooms(force = false) {
      if (this.rooms.length > 0 && !force) return;
      try {
        const res = await api.get('/api/rooms');
        this.rooms = res.data.data || [];
      } catch (err) {
        console.error('Failed to fetch rooms:', err);
      }
    },
    getServiceType(pkg, mode) {
      if (!pkg || !pkg.service_type_) return null;

      const rawName = pkg.service_type_.type_name;

      function getUnitName(unitNum) {
        if (unitNum.service_type_.unit == 0) return 'Mbps';
        else if (unitNum.service_type_.unit == 1) return 'Gbps';
        else return 'KVA';
      }

      const unit = mode == 'fetch' ? pkg.service_type_.unit : getUnitName(pkg); // Mbps, Gbps, KVA

      const combined = `${rawName} (${unit})`;

      const found = this.serviceTypeOptions.find(
        (opt) => opt.type_name === combined,
      );

      return found ? found.type_name : combined; // fallback
    },
    async fetchEvents() {
      this.loadingEvents = true;
      this.errorEvents = null;

      try {
        const res = await apiSelfService.get('/api/Event/GetAllEvents');
        const raw = res.data?.data ?? [];

        this.events = raw.map((ev) => this.formatEvent(ev, 'fetch'));
      } catch (error) {
        console.error('Failed to fetch events:', error);
        this.events = [];
        this.errorEvents =
          error.response?.data?.message || error.message || 'Unknown error';
      } finally {
        this.loadingEvents = false;
      }
    },
    addNewEvent(event) {
      console.log(event);
      setTimeout(() => {
        const formattedEvent = this.formatEvent(event, 'add');
        formattedEvent.status = 'Pending';
        this.events.unshift(formattedEvent);
      }, 2000);
    },
    formatEvent(ev, mode) {
      const from = ev.from_package_;
      const to = ev.to_package_;

      const pkg = to;

      return {
        id: ev.id,

        rack_name: ev.rack_?.rack_name ?? 'N/A',
        room_name: ev.rack_?.room_?.room_name ?? 'N/A',
        floor: ev.rack_?.room_?.floor ?? 'N/A',

        name: ev.rack_?.user_
          ? `${ev.rack_.user_.first_name} ${ev.rack_.user_.last_name}`
          : 'N/A',

        service_type: this.getServiceType(pkg, mode) ?? 'N/A',

        from_package: from?.package_name ?? 'N/A',
        to_package: to?.package_name ?? 'N/A',

        timestamp: ev.timestamp,
        status: ev.status,
      };
    },
    async fetchRacks() {
      try {
        const res = await apiSelfService.get('/api/Rack/GetAllRacks');
        const rawData = res.data?.data || [];

        this.racks = rawData.map((r) => {
          const bandwidthPkg = r.package_bandwidth_?.packages_ || null;
          const colocationPkg = r.package_colocation_?.packages_ || null;

          return {
            id: r.id,
            rack_name: r.rack_name,
            room_id: r.room_id,
            room_name: r.room_name,
            floor: r.floor,

            client_id: r.client_id || null,
            client_name: r.client_name || 'N/A',

            bandwidth_package: bandwidthPkg
              ? {
                  package_id: bandwidthPkg.id,
                  package_name: bandwidthPkg.package_name,
                  package_value: bandwidthPkg.value,
                  package_price: bandwidthPkg.price,
                  service_type_id: bandwidthPkg.service_type_?.id,
                  service_type_name: bandwidthPkg.service_type_?.type_name,
                  service_type_unit: bandwidthPkg.service_type_?.unit,
                }
              : null,

            colocation_package: colocationPkg
              ? {
                  package_id: colocationPkg.id,
                  package_name: colocationPkg.package_name,
                  package_value: colocationPkg.value,
                  package_price: colocationPkg.price,
                  service_type_id: colocationPkg.service_type_?.id,
                  service_type_name: colocationPkg.service_type_?.type_name,
                  service_type_unit: colocationPkg.service_type_?.unit,
                }
              : null,
          };
        });
      } catch (err) {
        console.error('❌ fetchRacks failed:', err);
      }
    },
    async fetchAllPackages() {
      try {
        const res = await apiSelfService.get(
          '/api/Package/GetAllServicePackages',
        );

        if (res.data?.success) {
          this.packages = res.data.data;
        }
      } catch (err) {
        console.error('Failed to load packages:', err);
      }
    },
    async fetchAllClients() {
      try {
        const res = await api.get('/Auth/clients');
        this.clients = res.data || [];
      } catch (err) {
        console.error('Failed to fetch clients:', err);
        this.clients = [];
      }
    },
    async preloadSelfServiceEventData() {
      await Promise.all([this.fetchEvents(), this.fetchRooms()]);
    },
    async preloadSelfServiceRackData() {
      await Promise.all([
        this.fetchAllPackages(),
        this.fetchRacks(),
        this.fetchRooms(),
        this.fetchAllClients(),
      ]);
    },
    applyFilters(payload, type) {
      if (type === 'event') {
        this.eventFilter = {
          active: false,
          searchKeyword: payload.searchKeywordTemp?.trim() || '',
          serviceType: payload.serviceTypeTemp || [],
          room: payload.roomTemp || [],
          floor: payload.floorTemp || [],
          dateTimeRange: payload.dateTimeRangeTemp || null,
          status: payload.status || [],
        };

        this.eventFilter.active =
          !!this.eventFilter.searchKeyword ||
          this.eventFilter.serviceType.length > 0 ||
          this.eventFilter.room.length > 0 ||
          this.eventFilter.floor.length > 0 ||
          !!this.eventFilter.dateTimeRange ||
          this.eventFilter.status.length > 0;
      } else if (type === 'rack') {
        this.rackFilter = {
          active: false,
          searchKeyword: payload.searchKeywordTemp?.trim() || '',
          room: payload.roomTemp || [],
          floor: payload.floorTemp || [],
          bandwidth_package: payload.bandwidthPackageTemp || [],
          colocation_package: payload.colocationPackageTemp || [],
          service_type: payload.serviceTypeTemp || [], // ✅ เพิ่มตรงนี้
        };

        this.rackFilter.active =
          !!this.rackFilter.searchKeyword ||
          this.rackFilter.room.length > 0 ||
          this.rackFilter.floor.length > 0 ||
          this.rackFilter.bandwidth_package.length > 0 ||
          this.rackFilter.colocation_package.length > 0 ||
          this.rackFilter.service_type.length > 0; // ✅ เพิ่มตรงนี้
      }
    },
    resetFilters(type) {
      if (type === 'event') {
        this.eventFilter = {
          active: false,
          searchKeyword: '',
          serviceType: [],
          room: [],
          floor: [],
          dateTimeRange: null,
          status: [],
        };
      } else if (type === 'rack') {
        this.rackFilter = {
          active: false,
          searchKeyword: '',
          room: [],
          floor: [],
          bandwidth_package: [],
          colocation_package: [],
          service_type: [],
        };
      }
    },
    async approveEvent(eventId, isApproved) {
      try {
        await apiSelfService.post('/api/Event/ApproveEvent', null, {
          params: {
            eventId,
            isApproved,
          },
        });

        ElMessage({
          message: isApproved
            ? 'Event approved successfully.'
            : 'Event rejected.',
          type: 'success',
        });
      } catch (error) {
        console.error('Failed to approve event:', error);
        ElMessage({
          message:
            error.response?.data?.message ||
            error.message ||
            'Failed to approve event.',
          type: 'error',
        });
      } finally {
        await this.fetchEvents();
      }
    },
    getServiceTypeTagColor(typeName) {
      switch (typeName) {
        case 'Bandwidth (Mbps)':
          return '#104aa0'; // blue
        case 'Bandwidth (Gbps)':
          return '#0db951'; // green
        case 'Colocation (KVA)':
          return '#bb4407'; // orange
        default:
          return '#7F7F7F'; // gray fallback
      }
    },
    getStatusTagColor(status) {
      switch (status) {
        case 'Pending':
          return '#ffc425'; // yellow
        case 'Canceled':
          return '#a200ff'; // dark red
        case 'NotApproved':
          return '#f47835'; // red
        case 'InProgress':
          return '#00aedb'; // blue
        case 'Success':
          return '#8ec127'; // green
        case 'Unsuccess':
          return '#d41243'; // red-orange
        default:
          return '#7F7F7F'; // gray fallback
      }
    },
    async editPackage(packageId, updatedData) {
      try {
        const payload = {
          id: packageId,
          package_name: updatedData.package_name,
          package_details: updatedData.package_details,
          value: updatedData.value,
          price: updatedData.price,
        };

        const res = await apiSelfService.put(
          '/api/Package/EditPackage',
          payload,
        );

        ElMessage({
          message: 'Package updated successfully.',
          type: 'success',
        });

        await this.fetchAllPackages();

        return res.data;
      } catch (error) {
        console.error('Failed to update package:', error);

        ElMessage({
          message:
            error?.response?.data?.message || 'Failed to update package.',
          type: 'error',
        });

        throw error;
      }
    },
    async deletePackage(packageId) {
      try {
        await apiSelfService.delete(`/api/Package/DeletePackage/${packageId}`);

        ElMessage.success('Package deleted successfully');

        await this.fetchAllPackages();
      } catch (error) {
        console.error('Failed to delete package:', error);

        ElMessage.error(
          error.response?.data?.message || 'Failed to delete package.',
        );

        throw error;
      }
    },
    async addPackage(payload) {
      try {
        await apiSelfService.post('/api/Package/AddPackage', payload);
        ElMessage.success('Package added successfully!');
        await this.fetchAllPackages();
      } catch (err) {
        console.error('Add package failed:', err);
        ElMessage.error(
          err?.response?.data?.message || 'Failed to add package.',
        );
        throw err;
      }
    },
    async editRack(payload) {
      try {
        await apiSelfService.put('/api/Rack/EditRack', payload);
        ElMessage.success('Rack updated successfully!');
      } catch (err) {
        console.error('Edit rack failed:', err);
        ElMessage.error(err?.response?.data?.message || 'Failed to edit rack.');
        throw err;
      } finally {
        await this.fetchRacks();
      }
    },
    async deleteRack(rackId) {
      try {
        await apiSelfService.delete(`/api/Rack/DeleteRack/${rackId}`);
        ElMessage.success('Rack deleted successfully!');
      } catch (err) {
        console.error('Delete rack failed:', err);
        ElMessage.error(
          err?.response?.data?.message || 'Failed to delete rack.',
        );
      } finally {
        await this.fetchRacks();
      }
    },
    async addRack(payload) {
      try {
        await apiSelfService.post('/api/Rack/AddRack', payload);
        ElMessage.success('Rack added successfully!');
      } catch (err) {
        console.error('Add rack failed:', err);
        ElMessage.error(err?.response?.data?.message || 'Failed to add rack.');
        throw err;
      } finally {
        await this.fetchRacks();
      }
    },
  },
});
