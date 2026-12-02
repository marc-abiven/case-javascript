fn os_port_open
 let o obj binary
 let s obj_option o

 log "port-open" s

 silent sudo os_run "setcap" "cap_net_bind_service=ep" binary
 //sudo os_run "getcap" binary
end
