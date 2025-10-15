/*
 * Done by: Brandon Neo
 */
package data_visualisation;

import java.io.IOException;

import org.apache.hadoop.io.IntWritable;
import org.apache.hadoop.io.Text;
import org.apache.hadoop.mapreduce.Reducer;

public class CaseReduce extends  Reducer<Text, IntWritable, Text, IntWritable>{
    @Override
    protected void reduce(Text key, Iterable<IntWritable> values, Reducer<Text, IntWritable, Text, IntWritable>.Context context) throws IOException, InterruptedException {
    	//System.out.println("reduce"); 
    	int total =0;
    		//System.out.println("what reduce is this "+parts[3]);
    	int count = 0;
    	int totalCount =0;
    	String name ="";
        for (IntWritable value: values) {
        	// String parts[] = value.toString().split("  ");
        	count += value.get();
   
         
        	
        } 
        String[] parts = key.toString().split(" "); 
        //System.out.println("MY CONTINENT "+parts[0]+" what count is this "+parts[1]);
   
      //  String str = Integer.toString(total);
       // System.out.println("my total is "+total + " "+name);
        context.write(key, new IntWritable(count));
       

    }
}
