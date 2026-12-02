fn os_port_close
 let o obj binary
 let s obj_option o

 log "port-close" s

 silent sudo os_run "setcap" "-r" binary
 //sudo os_run "getcap" binary
end
