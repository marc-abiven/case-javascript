fn call_expr_arg cpl:obj value:str
 //numeric

 if is_numeric value
  ret value

 //literal

 if is_lit value
  ret value

 //identifier

 if is_identifier value
  ret value

 //access

 if is_access value
  ret value

 //tuple

 if is_tuple value
  let a unwrap value

  check is_pair a

  let name front a
  let etc back a

  check is_identifier name
  check same etc "etc"

  ret concat "..." name
 end

 //any

 let value to_lit value
 let message space "Invalid argument" value

 stop message
end
